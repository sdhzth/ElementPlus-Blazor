// ElTable 表头/表体两张 table 内联钉死 table-layout:fixed 的回归探针。
// 宿主 CSS 写 table-layout:auto（普通优先级）时不再覆盖 → 标题列与内容零对齐偏差。
// 用法：NODE_PATH=<playwright 所在 node_modules> node verify-table-layout-override.cjs <baseUrl>
const { chromium } = require('playwright');
const BASE = process.argv[2] || 'http://127.0.0.1:5211';

(async () => {
  const browser = await chromium.launch({ channel: 'msedge', headless: true, args: ['--no-sandbox'] });
  const page = await browser.newPage({ viewport: { width: 950, height: 600 } });
  await page.goto(BASE + '/shijian-repro', { waitUntil: 'domcontentloaded', timeout: 60000 });
  await page.waitForSelector('.el-table__body', { timeout: 90000 });
  await page.waitForTimeout(1200);

  const measure = () => page.evaluate(() => {
    const h = [...document.querySelectorAll('.el-table__header thead th')].filter(t => t.textContent.trim() && !t.classList.contains('gutter'));
    const d = [...document.querySelectorAll('.el-table__body tbody tr:first-child td')];
    return {
      layout: getComputedStyle(document.querySelector('.el-table__header')).tableLayout,
      mis: h.map((x, i) => Math.round(d[i].getBoundingClientRect().x - x.getBoundingClientRect().x)),
    };
  });

  const checks = [];
  const push = (n, ok, d) => { checks.push(ok); console.log((ok ? 'PASS' : 'FAIL') + ' - ' + n + (d ? ' | ' + d : '')); };

  const before = await measure();
  push('默认渲染 fixed 且表头表体对齐', before.layout === 'fixed' && before.mis.every(x => x === 0), `layout=${before.layout} mis=${before.mis}`);

  await page.addStyleTag({ content: '.el-table__header, .el-table__body { table-layout: auto; }' });
  await page.waitForTimeout(300);
  const after = await measure();
  push('宿主 CSS auto 覆盖后仍 fixed 且零偏差', after.layout === 'fixed' && after.mis.every(x => x === 0), `layout=${after.layout} mis=${after.mis}`);

  const passed = checks.filter(Boolean).length;
  console.log(`\n${passed}/${checks.length} PASS`);
  await browser.close();
  process.exit(passed === checks.length ? 0 : 1);
})().catch(e => { console.error(e); process.exit(1); });
