const { chromium } = require('playwright');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const url = process.env.BASE_URL || 'http://127.0.0.1:5166';
const phase = process.argv[2] || 'exercise';
const suiteId = process.env.CRM_TEST_ID || 'LOCAL';
const marker = 'E2E-' + suiteId;
const screenshots = process.env.SCREENSHOT_DIR;
const output = screenshots && path.resolve(screenshots);

async function test() {
  const browser = await chromium.launch({
    headless: true, executablePath: process.env.CHROMIUM_PATH,
    args: process.env.CHROMIUM_NO_SANDBOX === '1' ? ['--no-sandbox'] : []
  });
  const page = await browser.newPage({ viewport: { width: 1440, height: 900 } });
  page.setDefaultTimeout(6000);
  const visit = async p => {
    const result = await page.goto(url + p);
    assert.equal(result.status(), 200, p);
  };
  const text = selector => page.locator(selector).innerText();
  const submit = async (label = 'Зберегти') => {
    await Promise.all([page.waitForLoadState('domcontentloaded'), page.getByRole('button', { name: label, exact: true }).click()]);
  };
  const row = title => page.locator('tbody tr').filter({ hasText: title });
  const record = title => row(title).getAttribute('data-record-id');
  const form = async (section, action, values, id) => {
    await visit('/' + section + '/' + action + (id ? '/' + id : ''));
    for (const [field, value] of Object.entries(values)) {
      const el = page.locator('#' + field);
      if (await el.evaluate(e => e.tagName === 'SELECT')) await el.selectOption(value);
      else await el.fill(value);
    }
    await submit();
  };
  const detail = async (section, id, expected) => {
    await visit('/' + section + '/Details/' + id);
    assert.match(await text('main'), expected);
  };
  const del = async (section, id) => {
    await visit('/' + section + '/Delete/' + id);
    await submit('Підтвердити видалення');
  };
  const dashboard = async (clients, repairs, amount) => {
    await visit('/');
    assert.equal(await text('#client-count'), String(clients));
    assert.equal(await text('#repair-count'), String(repairs));
    assert.equal((await text('#request-total')).replace(/\s|грн/g, '').replace(',', '.'), amount);
  };
  const capture = async (section, name) => {
    if (!output) return;
    fs.mkdirSync(output, { recursive: true });
    await visit(section);
    await page.screenshot({ path: path.join(output, name), fullPage: true });
  };
  try {
    assert.equal((await page.request.get(url + '/health/ready')).status(), 200);
    if (phase === 'exercise') {
      await dashboard(3, 2, '8650.00');
      await capture('/Scooters', 'scooters.png');
      await capture('/Requests', 'service-requests.png');
      await capture('/', 'dashboard.png');
      if (output) {
        await page.setViewportSize({ width: 390, height: 844 });
        await visit('/');
        assert.equal(await page.evaluate(() => document.documentElement.scrollWidth), 390);
        await page.screenshot({ path: path.join(output, 'dashboard-mobile.png'), fullPage: true });
        await page.setViewportSize({ width: 1440, height: 900 });
      }
      await form('Clients', 'Create', { Name: marker, Email: 'test@example.test' });
      const c = await record(marker);
      assert.ok(c);
      await form('Clients', 'Edit', { Name: marker + ' клієнт', Phone: '+380670001234' }, c);
      await detail('Clients', c, /\+380670001234/);
      await form('Scooters', 'Create', { Model: marker, Serial: marker, ClientId: c, Status: '0' });
      const s = await record(marker);
      assert.ok(s);
      await form('Scooters', 'Edit', { Model: marker + ' самокат', Status: '1' }, s);
      await detail('Scooters', s, /У ремонті/);
      await form('Scooters', 'Create', { Model: 'Повтор', Serial: marker, ClientId: c, Status: '0' });
      assert.match(await text('main'), /Такий серійний номер уже є/);
      await form('Requests', 'Create', { ScooterId: s, Description: marker, Price: '500.25', Status: '1' });
      const r = await record(marker);
      assert.ok(r);
      await dashboard(4, 3, '9150.25');
      await form('Requests', 'Edit', { Description: marker + ' ремонт', Price: '1444.66', Status: '2' }, r);
      await detail('Requests', r, /Виконана/);
      await dashboard(4, 3, '10094.66');
      await del('Clients', c);
      assert.match(await text('[role=alert]'), /Запис ще використовується/);
      await del('Scooters', s);
      assert.match(await text('[role=alert]'), /Запис ще використовується/);
      console.log('PASS: CRUD create/read/update ×3; recalculation ×3; unique serial; foreign keys; database readiness');
    } else if (phase === 'restart') {
      await dashboard(4, 3, '10094.66');
      await visit('/Requests');
      const r = await record(marker + ' ремонт');
      await detail('Requests', r, /1\s444,66/);
      await del('Requests', r);
      assert.equal(await row(marker).count(), 0);
      await visit('/Scooters');
      const s = await record(marker + ' самокат');
      await del('Scooters', s);
      assert.equal(await row(marker).count(), 0);
      await visit('/Clients');
      const c = await record(marker + ' клієнт');
      await del('Clients', c);
      assert.equal(await row(marker).count(), 0);
      await dashboard(3, 2, '8650.00');
      console.log('PASS: persistence after restart; deletion ×3; totals return to demo baseline');
    } else throw new Error('Expected exercise or restart');
  } finally { await browser.close(); }
}

test().catch(error => { console.error(error); process.exitCode = 1; });
