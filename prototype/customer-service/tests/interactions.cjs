const assert = require('node:assert/strict');
const desktop = [1440, 900],
  phone = [375, 667];
const retrySizes = [desktop, [1280, 720], [768, 1024], [390, 844], phone, [320, 568], [375, 350]];
const longText = 'X'.repeat(2000);
const mixed = '👋🏽你好é'.repeat(500);
const retry = '[data-do="retry"]';
const confirm = 'dialog[open] [data-do^="finish:"]';

module.exports = async function regressions({ p, scenario, act, sim, click, fill, state, submit, layout }) {
  const size = ([width, height]) => p.setViewportSize({ width, height });
  const chatId = async () => Number(await p.getAttribute('.chat', 'data-case'));
  const record = async (id) => (await state()).cases.find((c) => c.id === id);
  const audit = async (id, action) =>
    (await state()).events.filter((e) => e.resource === id && e.action === action && e.result === 'Success');
  const load = async (id) => (await state()).cases.filter((c) => c.agent === id).length;
  const draft = 'Keep this draft';
  const connected = () => p.waitForSelector('.connection .Connected');
  const terminalAttempt = async () => {
    await act('end');
    if (await p.locator(confirm).count()) await click(confirm);
  };
  async function blocked(n) {
    await scenario(n);
    if (n !== 9) await sim('offline');
    await fill('message', draft);
    const id = await chatId(),
      before = await record(id),
      result = n === 2 ? 'Cancelled' : 'Closed';
    const owner = n === 9 ? 'a0' : before.customer,
      work = await load('a0'),
      events = await audit(id, result);
    assert.equal(before.status, n === 2 ? 'Waiting' : 'Active');
    if (n === 9) assert.equal(before.agent, owner);
    assert.equal((await state()).connection[owner], 'Disconnected');
    await terminalAttempt();
    const after = await record(id);
    assert.equal(after.status, before.status, 'offline transition');
    assert.deepEqual(after.intervals, before.intervals);
    assert.equal(after.agent, before.agent);
    assert.deepEqual(after.messages, before.messages);
    assert.equal(await load('a0'), work);
    assert.deepEqual(await audit(id, result), events);
    assert.equal(await p.inputValue('textarea'), draft);
    assert.match(await p.innerText('#notice[role=status]'), /reconnect/i);
    await act('recover');
    await connected();
    assert.equal((await record(id)).status, before.status);
    await terminalAttempt();
    const final = await record(id);
    assert.equal(final.status, result);
    assert.equal(final.messages.length, before.messages.length + 1);
    assert.equal((await audit(id, result)).length, events.length + 1);
    assert.equal(await p.locator('.end').count(), 0);
  }
  // Change the simulated authority while the original confirmation is still on screen.
  async function stale(minutes) {
    await scenario(3);
    await sim('switch:a0');
    await click('a[href="#/agent/chat/4856"]');
    await act('end');
    await p.evaluate(async (mins) => {
      const m = await import('./scripts/model.js');
      m.disconnect(m.user());
      m.advance(mins);
      m.save();
    }, minutes);
    await click(confirm);
    assert.equal((await record(4856)).status, minutes === 5 ? 'Waiting' : 'Active');
    assert.equal((await audit(4856, 'Closed')).length, 0);
  }
  const position = () =>
    p.evaluate(() => {
      const list = document.querySelector('.transcript'),
        box = list.getBoundingClientRect();
      const first = [...list.querySelectorAll('article')].find(
        (el) => el.getBoundingClientRect().bottom > box.top + 1,
      );
      const latest = list.querySelector('article:last-child').getBoundingClientRect();
      return {
        seq: first.dataset.seq,
        offset: first.getBoundingClientRect().top - box.top,
        bottom: list.scrollHeight - list.scrollTop - list.clientHeight,
        lastVisible: latest.bottom <= box.bottom + 1 && latest.top < box.bottom,
      };
    });
  const indicator = p.locator('[data-do="latest"]');
  async function history() {
    await scenario(13);
    await act('jump');
    await p.waitForFunction(
      () =>
        JSON.parse(localStorage.getItem('harbour-cs005-v1')).cases.find((c) => c.id === 4849).reads.c7 > 4,
    );
    const start = await position(),
      cursor = (await record(4849)).reads.c7;
    assert(start.bottom > 1000);
    const anchored = async () => {
      const current = await position();
      assert.equal(current.seq, start.seq, 'first visible message changed');
      assert(Math.abs(current.offset - start.offset) <= 3, 'anchor moved more than 3 CSS px');
      assert(current.bottom > 1000);
      assert.equal((await record(4849)).reads.c7, cursor);
    };
    for (const label of ['1 new message', '2 new messages']) {
      await sim('incoming');
      await anchored();
      assert.equal(await indicator.count(), 1);
      assert((await indicator.innerText()).includes(label));
    }
    await sim('offline');
    await anchored();
    await act('recover');
    await connected();
    await anchored();
    await sim('miss');
    await sim('sync');
    await anchored();
    await sim('reverse');
    await anchored();
    assert.match(await indicator.innerText(), /5 new messages/);
    await indicator.focus();
    await p.keyboard.press('Enter');
    assert((await position()).lastVisible);
    assert.equal(await indicator.count(), 0);
    assert.equal((await record(4849)).reads.c7, cursor);
    assert(await p.isVisible('.jump'));
    await sim('switch:a0');
    assert.equal(await indicator.count(), 0);
    assert.equal(await p.locator('[data-case="4849"]').count(), 0);
    await layout('UX-003');
  }
  async function follow() {
    await scenario(3);
    const id = await chatId(),
      before = (await record(id)).messages.at(-1);
    await p.evaluate(() => {
      const list = document.querySelector('.transcript');
      list.scrollTop -= 32;
    });
    for (const event of ['incoming', 'incoming', 'reverse', 'sync']) {
      await sim(event);
      const pos = await position();
      assert(pos.lastVisible && pos.bottom <= 64);
      assert.equal(await indicator.count(), 0);
      assert(await p.isEditable('textarea'));
      await layout('UX-004');
    }
    const messages = (await record(id)).messages;
    assert.equal(messages.length, before.seq + 4);
    assert.equal(new Set(messages.map((m) => m.id)).size, messages.length);
    assert.equal(Number(await p.locator('article').last().getAttribute('data-seq')), messages.length);
  }
  async function failSend(fault, content, viewport) {
    await size(desktop);
    await scenario(3);
    await sim(fault);
    await size(viewport);
    const id = await chatId(),
      before = await record(id);
    await fill('message', content);
    await submit();
    await p.waitForSelector('.failure', { state: 'attached' });
    const item = (await state()).failures[before.customer + '-' + id];
    assert.equal(item.text, content);
    assert.equal(item.by, before.customer);
    assert.equal(item.interval, before.intervals.length);
    return { id, before, item };
  }
  // Measure without focus, scrolling or Playwright actionability checks.
  async function geometry(selector) {
    const result = await p.$eval(selector, (el) => {
      const b = el.getBoundingClientRect();
      let top = 0,
        left = 0,
        right = innerWidth,
        bottom = innerHeight;
      for (let a = el.parentElement; a; a = a.parentElement) {
        const r = a.getBoundingClientRect(),
          style = getComputedStyle(a);
        if (style.overflowY !== 'visible') {
          top = Math.max(top, r.top);
          bottom = Math.min(bottom, r.bottom);
        }
        if (style.overflowX !== 'visible') {
          left = Math.max(left, r.left);
          right = Math.min(right, r.right);
        }
      }
      return {
        width: b.width,
        height: b.height,
        bottom: b.bottom,
        clip: bottom,
        inside: b.top >= top - 1 && b.left >= left - 1 && b.right <= right + 1 && b.bottom <= bottom + 1,
        reachable: el.contains(document.elementFromPoint(b.left + b.width / 2, b.top + b.height / 2)),
      };
    });
    assert(result.inside && result.reachable, selector + ' clipped or covered ' + JSON.stringify(result));
    if (selector === retry) assert(result.height >= 44 && result.width >= 44);
  }
  async function compact(viewport, content) {
    await failSend('fail', content, viewport);
    await geometry(retry);
    await geometry('textarea');
    await geometry('#message button');
    const transcript = await p.locator('.transcript').boundingBox();
    assert(transcript.height > 48 && transcript.y >= 0 && transcript.y + transcript.height <= viewport[1]);
    await layout('UX-005 ' + viewport);
    assert.match(await p.innerText('.failure'), /Failed/);
    await p.focus('textarea');
    for (let i = 0; i < 3 && !(await p.locator(retry).evaluate((el) => el === document.activeElement)); i++)
      await p.keyboard.press('Shift+Tab');
    assert(await p.locator(retry).evaluate((el) => el === document.activeElement));
    await act('inspect');
    assert.equal(await p.innerText('dialog .original'), content);
    await p.keyboard.press('Escape');
    await geometry(retry);
    await p.keyboard.press('Tab');
    assert(await p.locator(retry).evaluate((el) => el === document.activeElement));
    await p.keyboard.press('Enter');
    assert.equal(await p.locator('.failure').count(), 0);
  }
  async function idempotent(fault) {
    const { id, before, item } = await failSend(fault, mixed, phone);
    assert.equal(item.fault, fault);
    assert.equal(item.caseId, id);
    await geometry(retry);
    const n = before.messages.length;
    assert.equal((await record(id)).messages.length, n + Number(fault === 'lost'));
    await fill('message', draft);
    await p.locator(retry).focus();
    await p.locator(retry).evaluate((button) => {
      button.click();
      button.click();
    });
    const c = await record(id),
      matches = c.messages.filter((m) => m.id === item.id);
    assert.equal(c.messages.length, n + 1);
    assert.equal(matches.length, 1);
    assert.equal(matches[0].text, mixed);
    assert.equal(matches[0].by, item.by);
    assert.equal(c.id, id);
    assert.equal(c.intervals.length, item.interval);
    assert.equal((await state()).failures[item.by + '-' + id], undefined);
    assert.equal(await p.locator('.failure').count(), 0);
    assert.equal(await p.inputValue('textarea'), draft);
    assert(await p.locator('textarea').evaluate((el) => el === document.activeElement));
  }
  async function staleRetry(requeue) {
    await size(desktop);
    await scenario(6);
    const c = await record(4856);
    const failed = (await state()).failures['a0-4856'];
    await p.evaluate(async (requeue) => {
      const m = await import('./scripts/model.js');
      if (requeue) {
        m.disconnect(m.user());
        m.advance(5);
        m.recover();
      } else m.end(m.getCase(4856), 'Closed', 'c0');
      m.save();
    }, requeue);
    await click(retry);
    const after = await record(4856);
    assert.equal(after.status, requeue ? 'Waiting' : 'Closed');
    assert.equal(after.messages.length, c.messages.length + 1);
    assert(!after.messages.some((m) => m.id === failed.id));
    assert.equal(await p.locator(retry).count(), 0);
  }
  const tests = {
    'UX-001': async () => {
      await size(desktop);
      await blocked(9);
      await stale(0);
      await stale(5);
    },
    'UX-002': async () => {
      await size(phone);
      await blocked(2);
      await blocked(3);
    },
    'UX-003': async () => {
      for (const v of [desktop, phone]) {
        await size(v);
        await history();
      }
    },
    'UX-004': async () => {
      for (const v of [desktop, phone]) {
        await size(v);
        await follow();
      }
    },
    'UX-005': async () => {
      for (const v of retrySizes) for (const message of [longText, mixed]) await compact(v, message);
    },
    'UX-006': async () => {
      for (const fault of ['fail', 'lost']) await idempotent(fault);
      await staleRetry(false);
      await staleRetry(true);
    },
  };
  const failures = [];
  for (const [id, test] of Object.entries(tests)) {
    try {
      await test();
      console.log(id, 'PASS');
    } catch (e) {
      console.error(id, e.message);
      failures.push(e);
      await p.keyboard.press('Escape');
    }
  }
  if (failures.length) throw new AggregateError(failures, 'Interaction failures');
};
