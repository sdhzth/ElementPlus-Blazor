#!/usr/bin/env node
// 验证：ElDialogGrow 内 textarea 字数统计（0/500 个字符）应绝对定位在 textarea 框内右下角
// （对应业务截图：count 疑似飘到框外右侧中部）
const { chromium } = require('playwright');

(async () => {
  const base = process.argv[2] || 'http://127.0.0.1:5203';
  const browser = await chromium.launch({ channel: 'msedge', headless: true, args: ['--no-sandbox'] });
  const page = await browser.newPage({ viewport: { width: 1280, height: 900 } });
  await page.goto(base + '/dialog', { waitUntil: 'domcontentloaded', timeout: 60000 });

  const openBtn = page.locator('button', { hasText: '弹窗内 textarea 字数统计' });
  await openBtn.waitFor({ timeout: 90000 });
  await openBtn.scrollIntoViewIfNeeded();
  await openBtn.click();
  await page.waitForSelector('#grow-wordlimit-textarea', { timeout: 30000 });
  await page.waitForTimeout(500);

  const r = await page.evaluate(() => {
    const ta = document.querySelector('#grow-wordlimit-textarea');
    const wrap = ta.closest('.el-textarea');
    const count = wrap.querySelector('.el-input__count');
    const a = ta.getBoundingClientRect(), c = count.getBoundingClientRect();
    const cs = getComputedStyle(count), ws = getComputedStyle(wrap);
    return {
      ta: { left: a.left, right: a.right, top: a.top, bottom: a.bottom },
      count: { left: c.left, right: c.right, top: c.top, bottom: c.bottom },
      text: count.textContent.trim(),
      countPosition: cs.position, wrapPosition: ws.position,
      bottomCss: cs.bottom, rightCss: cs.right,
    };
  });

  console.log('textarea:', JSON.stringify(r.ta));
  console.log('count  :', JSON.stringify(r.count), 'text="' + r.text + '"');
  console.log('css    : count.position=' + r.countPosition, 'wrap.position=' + r.wrapPosition,
              'count.bottom=' + r.bottomCss, 'count.right=' + r.rightCss);

  const inside = r.count.right <= r.ta.right + 1 && r.count.bottom <= r.ta.bottom + 1 &&
                 r.count.left >= r.ta.left - 1 && r.count.top >= r.ta.top - 1;
  const atBottomRight = (r.ta.bottom - r.count.bottom) <= 30 && (r.ta.right - r.count.right) <= 30;
  const checks = [
    ['count 绝对定位 (position=absolute)', r.countPosition === 'absolute'],
    ['wrapper position:relative (定位锚点)', r.wrapPosition === 'relative'],
    ['count 完全在 textarea 框内', inside],
    ['count 贴框内右下角 (右/下偏移 ≤30px)', atBottomRight],
    ['文案为 0 / 500 个字符', r.text.includes('0') && r.text.includes('500')],
  ];
  let pass = 0;
  checks.forEach(([name, ok]) => { console.log((ok ? 'PASS' : 'FAIL') + ' - ' + name); if (ok) pass++; });
  console.log(`${pass}/${checks.length} PASS`);

  await page.screenshot({ path: __dirname + '/verify-dialog-wordlimit.png' });
  await browser.close();
  process.exit(pass === checks.length ? 0 : 1);
})();
