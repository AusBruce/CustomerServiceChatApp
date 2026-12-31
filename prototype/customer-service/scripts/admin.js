import { db, mine, queue, available, categories, agents } from './model.js';
import {
  name,
  avatar,
  status,
  clock,
  day,
  iso,
  dateTime,
  duration,
  icon,
  esc,
  btn,
  link,
  input,
  select,
  submit,
  errorBox,
  empty,
  heading,
  table,
  page,
} from './ui.js';

const includes = (s, v) => !v || s.toLowerCase().includes(v.toLowerCase().trim());
const work = (a) => mine(a.id).length + ' / 3';
const wait = (c) =>
  c.status === 'Waiting' ? db.now - c.queued : (c.intervals[0]?.start ?? c.ended) - c.created;
export function staff(f) {
  const list = agents().filter(
    (a) => includes(a.name + ' ' + a.email, f.find) && (!f.state || a.state === f.state),
  );
  return (
    heading(
      'Agents',
      'Manage access and monitor workload.',
      link('admin/agents/new', icon('plus') + ' Create agent', 'button primary'),
    ) +
    `<form id="filter" class="filters">${input('find', 'Name or email', f.find, 'type="search" placeholder="Find an agent"')}${select('state', 'Account state', [['', 'All states'], 'Active', ['PendingActivation', 'Pending activation'], 'Disabled'], f.state)}${submit('Search')}</form>` +
    table(
      ['Agent', 'Email', 'Account', 'Availability', 'Workload'],
      list.map((a) => [
        link('admin/agents/' + a.id, avatar(a.id, 'small') + name(a.id), 'inline'),
        esc(a.email),
        status(a.state) + (a.locked ? ' · Temporarily locked' : ''),
        status(available(a)),
        work(a),
      ]),
    )
  );
}
export function staffForm(id) {
  const a = db.users[id];
  if (id !== 'new' && a?.role !== 'Agent') return empty('Agent unavailable');
  return `<div class="narrow">${link('admin/agents', icon('back') + ' Agents', 'inline')}${heading(a ? name(id) : 'Create agent', a ? 'Workload ' + work(a) : 'A simulated activation link will be available locally.')}
<form class="panel stack" id="staff">${a ? status(a.state) : ''}${input('name', 'Full name', a?.name, 'required maxlength="80"')}${input('email', 'Work email', a?.email, 'type="email" required placeholder="name@example.test" ' + (a ? 'readonly' : ''))}${errorBox}${submit(a ? 'Save name' : 'Create agent')}</form>
${a ? `<div class="panel stack"><h2>Account access</h2>${a.locked ? 'Temporarily locked · separate from account state' : ''}${a.state === 'PendingActivation' ? btn('resend', 'Resend activation') : ''}${a.state === 'Disabled' ? btn('reactivate', 'Reactivate') : btn('disable', 'Disable agent', 'danger')}</div>` : ''}</div>`;
}
export function cases(f, num) {
  const list = db.cases
    .filter(
      (c) =>
        includes(String(c.id), f.case) &&
        includes(db.users[c.customer].email, f.email) &&
        (!f.agent || c.intervals.some((i) => i.agent === f.agent)) &&
        (!f.status || c.status === f.status) &&
        (!f.date || iso(c.created) === f.date) &&
        (!f.cat || categories[c.cat] === f.cat) &&
        includes(c.order, f.order),
    )
    .sort((a, b) => (f.sort === 'Longest wait' ? wait(b) - wait(a) : b.created - a.created));
  return (
    heading('Conversations', 'Transcript access is read-only and audited.') +
    `<form id="filter" class="filters">
${input('case', 'Case ID', f.case)}${input('email', 'Customer email', f.email)}${select('agent', 'Agent', [['', 'All agents'], ...agents().map((a) => [a.id, a.name])], f.agent)}
${select('cat', 'Category', [['', 'All categories'], ...categories], f.cat)}${select('status', 'Status', [['', 'All statuses'], 'Waiting', 'Active', 'Closed', 'Cancelled'], f.status)}
${input('date', 'Created', f.date, 'type="date"')}${input('order', 'Order reference', f.order)}${select('sort', 'Sort', ['Newest first', 'Longest wait'], f.sort)}${submit('Apply')}${btn('clear', 'Clear')}</form>` +
    table(
      ['Case', 'Customer', 'Category', 'Status', 'Created', 'Wait'],
      list
        .slice(num * 20, num * 20 + 20)
        .map((c) => [
          link('admin/conversations/' + c.id, '#' + c.id),
          name(c.customer),
          categories[c.cat],
          status(c.status),
          dateTime(c.created),
          duration(wait(c)),
        ]),
    ) +
    (list.length ? page(list.length, 20, num) : '')
  );
}
export function logs(f, num) {
  const rows = db.events.filter((e) => includes(e.action + ' ' + e.actor + ' ' + e.resource, f.find));
  return (
    heading('Audit logs', 'Append-only simulation · times shown in UTC') +
    `<form id="filter" class="filters">${input('find', 'Action, actor or resource', f.find)}${submit('Search')}</form>` +
    table(
      ['ID', 'Actor', 'Role', 'Action', 'Resource', 'UTC', 'Result', 'Correlation'],
      rows
        .slice(num * 20, num * 20 + 20)
        .map((e) => [
          'E' + e.id,
          esc(e.actor),
          e.role,
          e.action,
          esc(e.resource),
          new Date(e.at).toISOString().slice(0, 19).replace('T', ' '),
          e.result,
          'SIM-' + e.id,
        ]),
    ) +
    (rows.length ? page(rows.length, 20, num) : '')
  );
}
const avg = (values) => {
  const v = values.filter(Number.isFinite);
  return (
    (v.length ? duration(Math.round(v.reduce((s, x) => s + x, 0) / v.length)) : 'N/A') +
    ` <small>n = ${v.length}</small>`
  );
};
const response = (c) => c.messages.find((m) => m.by && m.by !== c.customer)?.at - c.created;
const kpi = (i, t, v) => `<div class="metric"><div>${icon(i, 17)}${t}</div><strong>${v}</strong></div>`;
const charts = (title, items) =>
  `<section class="panel"><h2>${title}</h2>${items.map(([k, v]) => `<div class="bar"><span>${esc(k)}</span><div><i style="width:${(100 * v) / Math.max(1, ...items.map((x) => x[1]))}%"></i></div><b>${v}</b></div>`).join('')}</section>`;
const group = (list, keys, field) => keys.map((k) => [k, list.filter((c) => field(c) === k).length]);
const offset = (day, n) => new Date(Date.parse(day) + n * 86400000).toISOString().slice(0, 10);
export function reports(f, overview) {
  const today = iso(db.now),
    range = overview ? 'Today' : f.range || 'Last 7 Days';
  let from = offset(today, -({ Today: 0, Yesterday: 1, 'Last 7 Days': 6, 'Last 30 Days': 29 }[range] || 0)),
    to = range === 'Yesterday' ? from : today;
  if (range === 'Custom') {
    from = f.from || offset(today, -6);
    to = f.to || today;
  }
  const head =
    heading(
      overview ? 'Overview' : 'Analytics',
      dateTime(db.now) + ' · Melbourne',
      btn('refresh', icon('refresh') + ' Refresh'),
    ) +
    (overview
      ? ''
      : `<form class="filters" id="filter">${select('range', 'Reporting period', ['Today', 'Yesterday', 'Last 7 Days', 'Last 30 Days', 'Custom'], range)}${range === 'Custom' ? input('from', 'From', from, 'type="date" required') + input('to', 'To', to, 'type="date" required') + submit('Apply dates') : ''}</form>`);
  const days = (Date.parse(to) - Date.parse(from)) / 86400000 + 1;
  if (!(days > 0 && days <= 90) || to > today)
    return head + '<p role="alert">Choose 1–90 days up to today.</p>';
  if (f.error) return head + empty('Report unavailable', btn('refresh', 'Try again'));
  const cutoff = offset(today, -89);
  if (to < cutoff)
    return head + empty('Outside retention', 'Historical data is unavailable before ' + cutoff + '.');
  const within = (t) => !!t && iso(t) >= from && iso(t) <= to && iso(t) >= cutoff;
  const created = db.cases.filter((c) => within(c.created)),
    closed = db.cases.filter((c) => c.status === 'Closed' && within(c.ended));
  const intervals = db.cases.flatMap((c) => c.intervals).filter((i) => within(i.start));
  const daily = Array.from({ length: days }, (_, i) => offset(from, i))
    .filter((d) => d >= cutoff)
    .map((d) => [d.split('-').reverse().join('/'), created.filter((c) => iso(c.created) === d)]);
  const cancelled = created.filter((c) => c.status === 'Cancelled').length;
  const agentsTable = table(
    overview
      ? ['Agent', 'Availability', 'Load']
      : ['Agent', 'Accepts', 'Closures', 'Load now', 'Reply delay'],
    agents().map((a) => {
      const picks = intervals.filter((i) => i.agent === a.id);
      return overview
        ? [name(a.id), status(available(a)), work(a)]
        : [
            name(a.id),
            picks.length,
            closed.filter((c) => c.final === a.id).length,
            work(a),
            avg(picks.map((i) => i.reply - i.start)),
          ];
    }),
  );
  return (
    head +
    (from < cutoff ? `<p class="banner">Partial data · dates before ${cutoff} are unavailable.</p>` : '') +
    `<div class="metrics">${kpi('chat', overview ? 'New today' : 'New cases', created.length)}${overview ? kpi('queue', 'Waiting', queue().length) + kpi('inbox', 'Active', db.cases.filter((c) => c.agent).length) + kpi('team', 'Available agents', agents().filter((a) => available(a) === 'Available').length) : kpi('clock', 'Mean first wait', avg(created.map((c) => c.intervals[0]?.start - c.created))) + kpi('history', 'Mean duration', avg(closed.map((c) => c.ended - c.created))) + kpi('chart', 'Cancellation rate', (created.length ? ((100 * cancelled) / created.length).toFixed(1) + '%' : 'N/A') + ' <small>n = ' + created.length + '</small>')}${kpi('clock', 'Mean first response', avg(created.map(response)))}${kpi('tick', overview ? 'Closed today' : 'Closed', closed.length)}</div>` +
    (!created.length && !closed.length
      ? empty('No conversations in this period', 'Select another date range to see more data.', 'chart')
      : '') +
    (overview
      ? `<div class="grid"><section><h2>Agent workload</h2>${agentsTable}</section><section><h2>Longest waits</h2>${
          queue().length
            ? table(
                ['Case', 'Customer', 'Waiting'],
                queue()
                  .slice(0, 5)
                  .map((c) => [
                    link('admin/conversations/' + c.id, '#' + c.id),
                    name(c.customer),
                    duration(db.now - c.queued),
                  ]),
              )
            : empty('Queue clear')
        }</section></div>`
      : '') +
    `<div class="grid">${charts(
      'Daily volume',
      daily.map(([d, l]) => [d, l.length]),
    )}${charts(
      'Enquiries by category',
      group(created, categories, (c) => categories[c.cat]),
    )}
${
  overview
    ? ''
    : charts(
        'Current status of new cases',
        group(created, ['Waiting', 'Active', 'Closed', 'Cancelled'], (c) => c.status),
      ) +
      '<section><h2>Daily first response</h2>' +
      table(
        ['Created', 'Mean response'],
        daily.map(([d, l]) => [d, avg(l.map(response))]),
      ) +
      '</section>'
}</div>` +
    (overview ? '' : '<h2>Agent performance</h2>' + agentsTable)
  );
}
