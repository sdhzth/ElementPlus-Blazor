// 复现 Tooltip 包住「标签+输入框+按钮」时，点击按钮弹 Popconfirm 是否被 tooltip 文字遮挡。
// 用法：NODE_PATH=<playwright 所在 node_modules> node verify-tooltip-popconfirm.cjs <baseUrl>
const { chromium } = require('playwright');

const BASE = process.argv[2] || 'http://127.0.0.1:5206';

(async () => {
  const browser = await chromium.launch({ channel: 'msedge', headless: true, args: ['--no-sandbox'] });
  const page = await browser.newPage({ viewport: { width: 1280, height: 900 } });
  await page.goto(BASE + '/tooltip-popconfirm-repro', { waitUntil: 'domcontentloaded', timeout: 60000 });
  await page.waitForTimeout(1200);

  const checks = [];
  const push = (name, ok, detail) => { checks.push([name, ok, detail]); console.log((ok ? 'PASS' : 'FAIL') + ' - ' + name + (detail ? ' | ' + detail : '')); };

  for (const [tag, btnText] of [['A', '提交A'], ['B', '提交B']]) {
    const btn = page.locator('button', { hasText: btnText }).first();
    await btn.scrollIntoViewIfNeeded();
    await btn.hover();
    await page.waitForTimeout(400);
    await btn.click();
    await page.waitForTimeout(400);

    const r = await page.evaluate(() => {
      const tips = [...document.querySelectorAll('.el-tooltip__popper')].filter(e => e.getBoundingClientRect().width > 0);
      const confirms = [...document.querySelectorAll('.el-popconfirm')].filter(e => e.getBoundingClientRect().width > 0);
      const out = { tipZ: [], confZ: [], hit: null, hitText: null, confVisible: confirms.length > 0 };
      for (const t of tips) out.tipZ.push(getComputedStyle(t).zIndex);
      for (const c of confirms) out.confZ.push(getComputedStyle(c).zIndex);
      if (confirms.length) {
        const btns = [...confirms[0].querySelectorAll('.el-popconfirm__action button')];
        const br = (btns.find(x => x.textContent.includes('确定')) || btns[0]).getBoundingClientRect();
        const el = document.elementFromPoint(br.x + br.width / 2, br.y + br.height / 2);
        out.hitText = el ? el.textContent.trim().slice(0, 10) : null;
        out.hit = el ? (el.closest('.el-tooltip__popper') ? 'TOOLTIP' : el.closest('.el-popconfirm') ? 'POPCONFIRM' : el.tagName) : null;
      }
      return out;
    });

    push(tag + ' 确认框已弹出', r.confVisible, `tooltipZ=${r.tipZ} confirmZ=${r.confZ}`);
    push(tag + ' 确定按钮未被 tooltip 遮挡', r.hit === 'POPCONFIRM', `命中=${r.hit} 文本=${r.hitText}`);

    await page.mouse.move(5, 5);
    await page.keyboard.press('Escape');
    await page.waitForTimeout(300);
  }

  const passed = checks.filter(c => c[1]).length;
  console.log(`\n${passed}/${checks.length} PASS`);
  await browser.close();
  process.exit(passed === checks.length ? 0 : 1);
})().catch(e => { console.error(e); process.exit(1); });
