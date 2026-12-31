// Optional review harness. Run with isolated Playwright Core and axe-core.
const { chromium } = require('playwright-core'),
  axe = require('axe-core'),
  assert = require('node:assert/strict'),
  path = require('node:path');
const sizes = [
  [1920, 1080],
  [1440, 900],
  [1280, 720],
  [768, 1024],
  [390, 844],
  [375, 667],
  [320, 568],
  [767, 920],
  [1199, 800],
  [1200, 800],
  [1439, 900],
];
const url = process.env.PROTOTYPE_URL || 'http://127.0.0.1:8275/';
const capture = process.env.CAPTURE;
(async () => {
  const browser = await chromium.launch({ channel: 'chrome' });
  console.log('Chrome', browser.version(), 'axe', axe.version);
  try {
    const p = await browser.newPage();
    p.setDefaultTimeout(3500);
    const errors = [],
      issues = [];
    p.on('pageerror', (e) => errors.push(e.message));
    p.on('console', (m) => {
      if (m.type() === 'error') errors.push(m.text());
    });
    p.on('requestfailed', (request) => errors.push([request.url(), request.failure()?.errorText]));
    p.on('response', (r) => {
      if (!r.ok() && r.status() !== 304) errors.push(r.url());
    });
    const click = (s) => p.locator(s).first().click(),
      act = (a) => click('[data-do="' + a + '"]'),
      fill = (n, v) => p.fill('[name="' + n + '"]', v),
      choose = (n, v) => p.selectOption('[name="' + n + '"]', String(v));
    const sim = async (a) => {
      await act('review');
      await act(a);
    };
    const scenario = async (n) => {
      await act('review');
      await choose('scenario', n);
      await act('load');
    };
    const switchTo = (id) => sim('switch:' + id);
    const nav = (r) => click('a[href="#/' + r + '"]');
    const state = () => p.evaluate(() => JSON.parse(localStorage.getItem('harbour-cs005-v1')));
    const ensure = async (s) => p.locator(s).first().waitFor({ state: 'visible' });
    const text = async (t) => assert((await p.innerText('main')).includes(t), t + ' missing on ' + p.url());
    const expectRoute = (r) => assert.equal(p.url().split('#/')[1], r);
    const go = async (r) => {
      await p.goto(url + '#/' + r);
      await p.waitForFunction((v) => location.hash === '#/' + v, r);
      await p.waitForTimeout(40);
    };
    const submit = () => click('main form .primary');
    await p.goto(url);
    await ensure('nav');
    async function layout(label) {
      const overflow = await p.evaluate(() =>
        [
          document.documentElement,
          ...document.querySelectorAll('header,main,nav,.chat,.transcript,.context,.list'),
        ]
          .filter((e) => e.clientWidth && e.scrollWidth > e.clientWidth + 1)
          .map((e) => [e.className || e.nodeName, e.scrollWidth, e.clientWidth]),
      );
      if (overflow.length) errors.push([p.viewportSize(), label, overflow]);
    }
    async function shot(name) {
      if (!capture) return;
      const { width } = p.viewportSize();
      if (![1440, 390].includes(width)) return;
      await p.evaluate(() => (document.querySelector('#notice').textContent = ''));
      await p.waitForTimeout(520);
      await p.screenshot({
        path: path.join(capture, name + (width === 390 ? '-mobile' : '-desktop') + '.png'),
      });
    }
    if (process.argv.includes('matrix')) {
      for (const [width, height] of sizes) {
        await p.setViewportSize({ width, height });
        await sim('reset');
        await layout('inbox');
        await shot('inbox');
        await nav('agent/chat/4856');
        await layout('agent');
        if (width === 390) await shot('agent-chat');
        assert.equal(await p.isVisible('.context'), width >= 1200);
        assert.equal(await p.isVisible('.list'), width >= 768);
        await navOrBack();
        async function navOrBack() {
          if (width < 768) await click('.chathead a');
        }
        await nav('agent/queue');
        await layout('queue');
        await shot('queue');
        await switchTo('c0');
        await layout('home');
        await shot('home');
        await scenario(1);
        await nav('customer/new');
        await layout('new');
        await shot('enquiry');
        await choose('category', 'Store Enquiry');
        await fill('body', 'Can I collect my online order in Fitzroy?');
        await submit();
        await ensure('.chat');
        await layout('waiting');
        await shot('waiting');
        await switchTo('a0');
        await nav('agent/queue');
        await click('[data-do^="accept:4857:"]');
        await ensure('#message');
        await fill('message', 'Yes, please bring your order number.');
        await submit();
        await p.waitForFunction(() => document.querySelector('textarea').value === '');
        await sim('switch:c16');
        await nav('customer/chat/4857');
        await text('please bring');
        await act('end');
        await click('[data-do^="finish:"]');
        await text('Read-only');
        await scenario(3);
        await layout('customer');
        await shot('customer-chat');
        await switchTo('d');
        await layout('overview');
        await shot('overview');
        await nav('admin/agents');
        await layout('agents');
        await shot('agents');
        await nav('admin/analytics');
        await layout('analytics');
        await shot('analytics');
        await choose('range', 'Today');
        await layout('today');
        const expected = (await state()).cases.filter((c) =>
          new Date(c.created + 11 * 3600000).toISOString().startsWith('2026-12-15'),
        ).length;
        assert.equal(Number(await p.locator('.metric strong').first().innerText()), expected);
        console.log('Journey', width, height);
      }
    }
    if (process.argv.includes('views')) {
      const routes = [
        'login',
        'register',
        'staff/login',
        'account/forgot',
        'account/reset',
        'account/verify',
        'account/activate',
        'customer',
        'customer/new',
        'customer/chat/4856',
        'customer/history',
        'customer/profile',
        'agent/inbox',
        'agent/queue',
        'agent/chat/4856',
        'agent/history',
        'agent/profile',
        'admin',
        'admin/agents',
        'admin/agents/new',
        'admin/agents/a0',
        'admin/conversations',
        'admin/conversations/4856',
        'admin/analytics',
        'admin/audit',
        'admin/profile',
      ];
      await p.addInitScript({ content: axe.source });
      await p.addScriptTag({ content: axe.source });
      for (const [width, height] of [
        [1440, 900],
        [320, 568],
      ]) {
        await p.setViewportSize({ width, height });
        await sim('reset');
        await sim('login');
        for (const [i, r] of routes.entries()) {
          if (i === 7) await switchTo('c0');
          if (i === 8) await scenario(1);
          if (i === 9) await scenario(3);
          if (i === 12) await switchTo('a0');
          if (i === 17) await switchTo('d');
          await go(r);
          await layout(r);
          expectRoute(r);
          assert(!(await p.innerText('main')).includes('Access unavailable'), r);
          if (i === 8) await ensure('#enquiry');
          const failures = await p.evaluate(async () =>
            (
              await axe.run({
                runOnly: { type: 'tag', values: ['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa', 'wcag22aa'] },
              })
            ).violations.map((v) => [v.id, v.nodes[0].target, v.nodes[0].failureSummary]),
          );
          if (failures.length) issues.push([width, r, failures]);
        }
        console.log('26 views', width);
      }
    }
    if (process.argv.includes('flows')) await flows();
    if (process.argv.includes('regressions')) {
      await require('./interactions.cjs')({ p, scenario, act, sim, click, fill, state, submit, layout });
    }
    console.log(
      'Errors',
      JSON.stringify(errors.slice(0, 8)),
      errors.length,
      'axe findings',
      issues.length,
      JSON.stringify(issues.slice(-5)),
    );
    assert.equal(errors.length + issues.length, 0);
    async function flows() {
      await p.setViewportSize({ width: 1280, height: 720 });
      await sim('reset');
      await p.keyboard.press('Tab');
      await act('review');
      await p.keyboard.press('Shift+Tab');
      assert(await p.evaluate(() => !!document.activeElement.closest('dialog')));
      await p.keyboard.press('Escape');
      assert(await p.evaluate(() => document.activeElement.dataset.do === 'review'));
      await sim('login');
      await nav('register');
      await submit();
      await nav('account/verify');
      await submit();
      await fill('email', 'tess.green@example.test');
      await submit();
      await ensure('.feature');
      await nav('customer/new');
      await choose('category', 'Shipping & Delivery');
      await fill('body', '   ');
      await submit();
      await text('1–2,000');
      await fill('body', 'Parcel enquiry');
      await sim('fail');
      await submit();
      await ensure('.error:not(:empty)');
      assert.equal(await p.inputValue('textarea'), 'Parcel enquiry');
      await submit();
      await ensure('.chat');
      await p.reload();
      await text('Parcel enquiry');
      await go('customer/new');
      await text('already have');
      await p.goBack();
      await ensure('.chat');
      await act('end');
      await click('[data-do^="finish:"]');
      await text('Read-only');
      await scenario(2);
      await fill('message', '你好 👋🏽');
      await submit();
      await ensure('article:nth-last-child(1)');
      await p.waitForTimeout(400);
      await text('你好');
      await scenario(4);
      await click('[data-do^="accept:"]');
      assert.equal((await state()).cases.filter((c) => c.agent === 'a0').length, 3);
      await scenario(5);
      await click('[data-do^="accept:"]');
      assert.equal((await state()).cases.find((c) => c.id === 4852).agent, 'a1');
      await act('availability');
      await act('pref:Away');
      await click('[data-do^="accept:"]');
      expectRoute('agent/queue');
      for (const n of [6, 7]) {
        await scenario(n);
        await text('You’ll receive');
        await act('retry');
        assert.equal((await state()).cases.at(-1).messages.filter((m) => m.id === 'demo-retry').length, 1);
      }
      await scenario(8);
      await act('recover');
      await p.waitForTimeout(1500);
      await text('next step');
      await sim('miss');
      const len = (await state()).cases.at(-1).messages.length;
      await sim('sync');
      assert.equal((await state()).cases.at(-1).messages.length, len);
      await sim('reverse');
      assert.deepEqual(
        await p
          .locator('.bubble')
          .allTextContents()
          .then((items) => items.slice(-2)),
        ['One more detail about delivery…', 'The side entrance is open until 5 pm.'],
      );
      assert.equal((await state()).cases.at(-1).messages.length, len + 2);
      await sim('exhaust');
      await text('Failed');
      await scenario(9);
      await act('recover');
      await p.waitForTimeout(1500);
      await sim('time:1');
      assert.equal((await state()).cases.at(-1).agent, 'a0');
      await scenario(10);
      await text('Access unavailable');
      await switchTo('c0');
      await nav('customer/chat/4856');
      await text('Waiting');
      await scenario(11);
      await text('Read-only');
      await act('review');
      await choose('preview', 0);
      await go('agent/chat/4856');
      await text('Read-only');
      assert.equal(await p.locator('nav a').count(), 2);
      await go('admin');
      await text('Access unavailable');
      await go('agent/history');
      await text('Access unavailable');
      await scenario(12);
      await text('Cancelled');
      await scenario(13);
      await p.waitForTimeout(600);
      const long = async () => (await state()).cases.find((c) => c.customer === 'c7' && c.agent);
      assert.equal((await long()).reads.c7, 4);
      await act('jump');
      await p.waitForTimeout(650);
      assert((await long()).reads.c7 > 4);
      await act('review');
      await choose('preview', 0);
      await nav('customer/chat/4849');
      await ensure('.earlier');
      await act('older');
      assert.equal(await p.locator('article').count(), 60);
      await scenario(14);
      await act('disable');
      await act('confirmDisable');
      assert.equal((await state()).users.a0.state, 'Disabled');
      assert.equal((await state()).cases.filter((c) => c.agent === 'a0').length, 0);
      await act('reactivate');
      await nav('admin/conversations');
      await nav('admin/conversations/4856');
      assert.equal((await state()).events[0].action, 'Transcript viewed');
      assert.equal(await p.locator('textarea').count(), 0);
      await nav('admin/agents');
      await nav('admin/agents/new');
      await fill('name', 'Lea Ray');
      await fill('email', 'lea@example.test');
      await submit();
      await act('resend');
      await scenario(15);
      await ensure('.chat');
      await sim('time:15');
      await ensure('#auth');
      await scenario(16);
      await text('No conversations');
      await sim('partial');
      await text('Partial data');
      await sim('reportError');
      await text('Report unavailable');
      await act('refresh');
      await sim('reset');
      assert.equal((await state()).cases.length, 56);
      await sim('login');
      await fill('email', 'alex.morgan@example.test');
      await submit();
      await text('Sign-in unavailable');
      await nav('account/forgot');
      await submit();
      await nav('account/reset');
      await submit();
      await ensure('#auth');
      await sim('activate');
      await submit();
      assert.equal((await state()).users.a4.state, 'Active');
      await sim('reset');
      await sim('extraTab');
      await sim('dropTab');
      await sim('time:5');
      assert.equal((await state()).cases.at(-1).agent, 'a0');
      await sim('dropTab');
      await sim('time:5');
      assert.equal((await state()).cases.at(-1).status, 'Waiting');
      await act('review');
      await choose('identity', 'a1');
      await nav('agent/queue');
      await click('[data-do^="accept:4856:"]');
      await act('end');
      await click('[data-do^="finish:"]');
      await text('Read-only');
      await switchTo('a0');
      await go('agent/chat/4856');
      await text('Access unavailable');
      await scenario(3);
      await p.setViewportSize({ width: 375, height: 350 });
      await fill('message', 'Z'.repeat(2000));
      await layout('short viewport');
      const box = await p.locator('#message button').boundingBox();
      assert(box.y + box.height <= 350 && box.height <= 52);
      await submit();
      await p.waitForTimeout(450);
      await layout('unbroken text');
      console.log('S01–S16, access, keyboard, validation, reflow and reset passed');
    }
  } finally {
    await browser.close();
  }
})();
