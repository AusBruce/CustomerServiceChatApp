export const categories = [
  'Order Enquiry',
  'Shipping & Delivery',
  'Returns & Refunds',
  'Product Enquiry',
  'Store Enquiry',
  'General Enquiry',
];
export const start = Date.parse('2026-12-15T00:42:00Z');
export const minute = 60000;
const topics = [
  ['Can I update the order I placed this morning?', 'I can check whether the warehouse has started packing.'],
  [
    'Hi, my order was due yesterday but the tracking hasn’t updated. Could you check it for me?',
    'I’ll check the latest scan with our delivery team.',
  ],
  [
    'Can I return a jacket that’s a size too small?',
    'Yes, keep the tags attached and include your order slip.',
  ],
  ['Do you have the coastal throw in sage?', 'I can check stock at your local store.'],
  ['Is the Fitzroy shop open this Sunday?', 'Yes, our Sunday hours are 10 am to 4 pm.'],
  ['Can I use a gift card online?', 'Yes, enter the card number at checkout.'],
];
const names = [
  'Mia Chen',
  'Luca Bell',
  'Grace Wilson',
  'Ari Singh',
  'Olivia Brooks',
  'Noah Park',
  'Zoe Stewart',
  'Elijah McKenzie-Waters',
  'Charlotte Alexandra Montgomery-Richardson',
  'Amelia Tran',
  'Mason Wu',
  'Willow West',
  'Isla Fox',
  'Kai Owen',
  'Ruby Shaw',
  'Ben Scott',
];
export function person(id, name, role = 'Customer', state = 'Active') {
  return {
    id,
    name,
    role,
    email: name.toLowerCase().split(' ').slice(0, 2).join('.') + '@example.test',
    state,
    verified: state === 'Active',
    preference: 'Available',
    connections: state === 'Active' ? 1 : 0,
  };
}
export function post(c, by, text, at, id) {
  if (id && c.messages.some((m) => m.id === id)) return;
  const seq = c.messages.length + 1;
  c.messages.push({ seq, id: id || c.id + '-' + seq, by, text, at });
  if (by && by === c.agent) c.intervals.at(-1).reply ??= at;
}
export function createCase(id, customer, cat, order, first, at) {
  const c = {
    id,
    customer,
    cat,
    order,
    status: 'Waiting',
    created: at,
    queued: at,
    intervals: [],
    messages: [],
    reads: {},
  };
  post(c, customer, first, at);
  return c;
}
export function assign(c, a, time) {
  c.agent = a.id;
  c.status = 'Active';
  c.intervals.push({ agent: a.id, start: time, lower: c.intervals.at(-1)?.endSeq || 0 });
  post(c, null, a.name + ' joined the conversation', time);
}
export function finish(c, status, time) {
  const prev = c.agent;
  c.status = status;
  if (status === 'Waiting') c.queued = time;
  else c.ended = time;
  if (status === 'Closed') c.final = prev;
  post(
    c,
    null,
    status === 'Waiting'
      ? 'Conversation returned to the queue'
      : status === 'Closed'
        ? 'Conversation closed'
        : 'Enquiry cancelled',
    time,
  );
  if (prev) Object.assign(c.intervals.at(-1), { end: time, endSeq: c.messages.length });
  c.agent = null;
}
export function seed() {
  const users = Object.fromEntries(
    [
      ...names.map((n, i) => person('c' + i, n)),
      ...['Alex Morgan', 'Priya Shah', 'Tom Walker', 'Jules Hill', 'Finn Lee', 'Ava King'].map((n, i) =>
        person('a' + i, n, 'Agent', i === 4 ? 'PendingActivation' : i === 5 ? 'Disabled' : 'Active'),
      ),
      person('d', 'Sam Taylor', 'Admin'),
    ].map((u) => [u.id, u]),
  );
  users.a3.locked = true;
  users.a3.connections = 0;
  const cases = [];
  function make(customer, cat, age, order = '', body = topics[cat][0]) {
    const c = createCase(4801 + cases.length, 'c' + customer, cat, order, body, start - age * minute);
    cases.push(c);
    return c;
  }
  for (let i = 0; i < 48; i++) {
    const cat = i % 6;
    const c = make(
      i < 14 ? 0 : i % 16,
      cat,
      Math.floor(i / 3) * 1440 + 380 - (i % 3) * 85,
      'AU-' + (8102 + i),
    );
    const t = c.created,
      a = users['a' + (i % 3)];
    if (i % 7 !== 0) {
      assign(c, a, t + (1 + (i % 8)) * minute);
      if (i % 9 === 1) {
        finish(c, 'Waiting', t + 12 * minute);
        if (i === 10) {
          finish(c, 'Cancelled', t + 13 * minute);
          continue;
        }
        assign(c, users.a2, t + 15 * minute);
      }
      post(c, c.agent, topics[cat][1], c.intervals.at(-1).start + ((i % 4) + 1) * minute);
      post(c, c.customer, 'Thanks for your help!', t + 23 * minute);
      finish(c, 'Closed', t + (25 + (i % 17)) * minute);
    } else finish(c, 'Cancelled', t + 4 * minute);
    c.reads[c.customer] = c.messages.length;
  }
  const long = make(7, 0, 235, 'AU-9607');
  assign(long, users.a1, long.created + minute);
  for (let i = 0; i < 104; i++)
    post(
      long,
      i % 2 ? 'a1' : 'c7',
      i === 8
        ? '谢谢！ A replacement works for me 🌏'
        : i === 17
          ? 'Product code ' + 'AU98'.repeat(40)
          : i % 2
            ? 'I’ve checked item ' + Math.ceil(i / 2) + ' on the group order. It’s ready for dispatch.'
            : 'Could you also confirm the delivery for item ' + (1 + i / 2) + '?',
      long.created + (i + 2) * minute,
    );
  long.reads.c7 = 4;
  const extra = make(6, 3, 38);
  assign(extra, users.a2, start - 33 * minute);
  const second = make(1, 2, 24, 'AU-9841');
  assign(second, users.a0, start - 21 * minute);
  post(second, 'a0', topics[2][1], start - 19 * minute);
  post(second, 'c1', 'Great, how do I get a return label?', start - 4 * minute);
  second.reads.c1 = 3;
  second.reads.a0 = 1;
  for (let i = 0; i < 4; i++) make(2 + i, [0, 3, 4, 5][i], 17 - i * 5);
  const c = make(0, 1, 12, 'AU-9862');
  assign(c, users.a0, start - 10 * minute);
  post(c, 'a0', 'Hi Mia, I’m happy to help. Is this for order AU-9862?', start - 9 * minute);
  post(c, 'c0', 'Yes, that’s the one. It’s going to Carlton, VIC.', start - 7 * minute);
  post(
    c,
    'a0',
    'Thanks for confirming. Your parcel reached the Melbourne depot this morning and is out for delivery.',
    start - 5 * minute,
  );
  post(c, 'c0', 'That’s a relief! Will I get a text when it arrives?', start - 2 * minute);
  c.reads.c0 = 5;
  c.reads.a0 = 4;
  return {
    now: start,
    users,
    cases,
    events: [],
    serial: 0,
    failures: {},
    fault: '',
    tickets: {},
    connection: {},
    hidden: {},
    scenario: 0,
  };
}
