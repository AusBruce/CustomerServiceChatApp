import {
  db,
  view,
  user,
  active,
  mine,
  queue,
  unread,
  visible,
  allowed,
  available,
  connection,
  categories,
  agents,
} from './model.js';
import {
  name,
  avatar,
  status,
  badge,
  clock,
  day,
  dateTime,
  duration,
  icon,
  esc,
  ib,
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
  home,
  route,
} from './ui.js';

export const chatPath = (c) =>
  user().role === 'Admin' ? 'admin/conversations/' + c.id : user().role.toLowerCase() + '/chat/' + c.id;
export const draftKey = (c) => view.id + '-' + c.id;
const current = () => active() || db.cases.filter((c) => c.customer === view.id).at(-1);
export function navigation() {
  const role = user().role;
  const links =
    role === 'Agent'
      ? [
          ['inbox', 'Inbox', 'agent/inbox'],
          ['queue', 'Queue', 'agent/queue', queue().length],
          ['history', 'History', 'agent/history'],
          ['user', 'Profile', 'agent/profile'],
        ]
      : role === 'Customer'
        ? [
            ['home', 'Home', 'customer'],
            [
              'chat',
              'Chat',
              current() ? chatPath(current()) : 'customer/new',
              active() ? unread(active()) : 0,
            ],
            ['history', 'History', 'customer/history'],
            ['user', 'Profile', 'customer/profile'],
          ]
        : [
            ['grid', 'Overview', 'admin'],
            ['team', 'Agents', 'admin/agents'],
            ['chat', 'Cases', 'admin/conversations'],
            ['chart', 'Analytics', 'admin/analytics'],
            ['audit', 'Audit logs', 'admin/audit'],
            ['user', 'Profile', 'admin/profile'],
          ];
  return links
    .slice(0, view.phase ? links.length : 2)
    .map(([i, title, to, n]) => {
      const selected =
        route() === to ||
        (title === 'Inbox' && route().startsWith('agent/chat')) ||
        (title === 'Chat' && route().startsWith('customer/chat')) ||
        (role === 'Admin' && to !== 'admin' && route().startsWith(to + '/'));
      return `<a href="#/${to}" ${selected ? 'aria-current="page"' : ''}>${icon(i, 22)}${title}${badge(n)}</a>`;
    })
    .join('');
}
export function shell(content, wide) {
  const u = user(),
    role = u?.role;
  return `<header>${u ? ib('menu', 'menu', 'Toggle workspace navigation', 'tablet plain') : ''}<div class="brand"><img src="assets/mark.svg" width="33" height="33" alt="">Harbour</div>
<span class="area">${role === 'Customer' ? 'Customer support' : role ? role + ' workspace' : 'Support portal'}</span>
<div class="grow"></div>
${role === 'Agent' && view.phase ? btn('availability', status(available(u)) + icon('down', 15), 'plain availability') : ''}
${btn('review', icon('sliders') + ' P' + view.phase + ' <span>Simulation</span><span class="mobile">Demo</span><span class="sr">controls</span>', 'simulate')}
${u ? btn('account', avatar(u.id, 'small') + '<strong>' + name(u.id) + '</strong><span class="sr">Account menu</span>' + icon('down', 14), 'plain account') : ''}</header>
<div class="shell ${role || ''} ${wide ? 'wide' : ''}">${u ? `<nav aria-label="Workspace">${navigation()}</nav>` : ''}
<main id="main" tabindex="-1" class="${wide ? 'workspace' : ''}">${content}</main></div>`;
}
export function caseTile(c, selected) {
  const last = visible(c).at(-1);
  return `<a class="thread ${selected ? 'selected' : ''}" href="#/${chatPath(c)}" ${selected ? 'aria-current="page"' : ''}>${avatar(c.customer)}
<div class="grow"><div class="row"><strong>${name(c.customer)}</strong><small>${clock(last.at)}</small></div>
<div class="topic">${categories[c.cat]}</div><div class="row"><span class="clip">${last.by === view.id ? 'You: ' : ''}${esc(last.text)}</span>${badge(unread(c))}</div></div></a>`;
}
export function inbox(c, preferred) {
  const all = mine().sort((a, b) => visible(b).at(-1).at - visible(a).at(-1).at);
  const chosen = c || all.find((item) => item.id === preferred) || all[0];
  return `<section class="list ${c ? 'hideMobile' : ''}"><div class="pad"><div class="row"><h1>Inbox ${badge(all.length)}</h1>${view.phase ? '<small data-total>' + all.reduce((n, x) => n + unread(x), 0) + ' unread</small>' : ''}</div>
<div class="row capacity"><span>Workload</span><div class="bars">${[0, 1, 2].map((i) => '<i class="' + (i < all.length ? 'filled' : '') + '"></i>').join('')}</div>${all.length} / 3</div></div>
<div class="threads">${all.map((x) => caseTile(x, x === chosen)).join('') || empty('Inbox clear', 'Accept a waiting enquiry to start chatting.')}</div>
${link('agent/queue', icon('queue') + ' Waiting queue ' + badge(queue().length) + icon('next'), 'shortcut')}</section>
${chosen ? chat(chosen, !c) : '<div class="centre hideMobile">' + empty('Ready for another conversation?', link('agent/queue', 'Open queue', 'primary button')) + '</div>'}`;
}
export function details(c) {
  const fields = [
    ['mail', 'Email', esc(db.users[c.customer].email)],
    ['hash', 'Case ID', '#' + c.id],
    ['tag', 'Category', categories[c.cat]],
    ['box', 'Order reference', esc(c.order) || 'None'],
  ];
  if (view.phase)
    fields.push(
      ['info', 'Status', c.status],
      ['user', c.ended ? 'Final agent' : 'Current agent', name(c.agent || c.final)],
      ['calendar', 'Created', dateTime(c.created)],
      ['clock', 'Assigned', c.intervals.length ? dateTime(c.intervals.at(-1).start) : 'Unassigned'],
    );
  return `<h2>Customer details</h2><div class="person">${avatar(c.customer, 'big')}<strong>${name(c.customer)}</strong></div>${fields.map(([i, k, v], n) => `${n === 1 ? '<hr><h2>Conversation</h2>' : ''}<div class="fact">${icon(i)}<div><small>${k}</small>${v}</div></div>`).join('')}`;
}
export function messages(c, limit = 30, append = false) {
  const admin = user().role === 'Admin',
    list = visible(c);
  return (
    (append
      ? ''
      : (list.length > limit ? btn('older', 'Earlier messages', 'earlier') : '') +
        `<div class="date">${day(c.created) === day(db.now) ? 'Today' : day(c.created)}</div>`) +
    list
      .slice(-limit)
      .map((m) => {
        if (!m.by) return `<div class="system" data-seq="${m.seq}">${esc(m.text)} · ${clock(m.at)}</div>`;
        const own = m.by === view.id || (admin && m.by !== c.customer);
        const recipient =
          m.by !== c.customer
            ? c.customer
            : c.intervals.find((i) => m.seq > i.lower && m.seq <= (i.endSeq || Infinity))?.agent;
        const read = view.phase && recipient && c.reads[recipient] >= m.seq;
        const pending = db.failures[draftKey(c)]?.id === m.id;
        return `<article data-seq="${m.seq}" class="msg ${own ? 'out' : ''}">${!own ? avatar(m.by, 'small') : ''}<div><div class="bubble">${esc(m.text)}</div><small><span class="sr">${name(m.by)} </span>${admin ? name(m.by) + ' · ' : ''}${clock(m.at)} ${own && !admin ? (pending ? ' · Unconfirmed' : read ? icon('read', 16) + ' Read' : icon('tick', 15) + ' Sent') : ''}</small></div></article>`;
      })
      .join('')
  );
}
function preview(text) {
  const graphemes = new Intl.Segmenter('en', { granularity: 'grapheme' }).segment(text);
  const cutoff = Array.from(graphemes)[72]?.index;
  return cutoff ? text.slice(0, cutoff) + '…' : text;
}

export function chat(c, hidden = false) {
  const admin = user().role === 'Admin',
    agent = user().role === 'Agent',
    other = agent || admin ? c.customer : c.agent || c.final;
  const label = other ? name(other) : 'Customer support';
  const fail = db.failures[draftKey(c)],
    off = connection() !== 'Connected';
  const history = admin
    ? `<h2>Assignment history</h2>${c.intervals.map((i) => `<p>${name(i.agent)}<br>${dateTime(i.start)}<br>${i.end ? 'Until ' + dateTime(i.end) : 'Current'}</p>`).join('') || 'No assignments'}`
    : '';
  return `<section class="chat ${hidden ? 'hideMobile' : ''}" data-case="${c.id}">
<div class="chathead">${agent ? '' : '<h1 class="sr">Conversation</h1>'}${link(admin ? 'admin/conversations' : home(), icon('back') + '<span class="sr">Back</span>', 'icon button plain ' + (agent ? 'mobile' : ''))}
${other ? avatar(other) : icon('chat', 28)}
<div class="grow"><div class="inline"><h2>${label}</h2>${status(c.status)}</div><small>#${c.id} · ${categories[c.cat]}</small></div>
${!admin && !c.ended ? btn('end', c.agent ? 'Close<span> chat</span>' : 'Cancel', 'end') : ''}
${agent || admin ? ib('details', 'info', 'Case details', 'drawerButton') : ''}</div>
${c.status === 'Waiting' ? '<div class="banner">Waiting for an agent · ' + duration(db.now - c.queued) + ' elapsed. ' + (admin ? '' : 'You can leave and return here.') + '</div>' : ''}
${!admin && off ? '<div class="banner">' + connection() + ' · ' + btn('recover', 'Retry connection', 'text') + '</div>' : ''}
${!admin && unread(c) ? btn('jump', 'Jump to first unread · ' + unread(c), 'jump') : ''}
<div tabindex="0" class="transcript" aria-label="Conversation messages" role="region">${messages(c)}</div>
${
  c.ended || admin
    ? `<div class="terminal">${admin ? 'Audited access' : 'Conversation ' + c.status.toLowerCase()} · Read-only ${!agent && !admin && !active() ? link('customer/new', 'Start new enquiry', 'button primary') : ''}</div>`
    : `<div class="compose">
${
  fail
    ? `<div class="failure">
<div class="grow"><strong>${fail.fault === 'lost' ? 'Acknowledgement lost' : 'Failed'}</strong>
<div class="clip">${esc(preview(fail.text))}</div></div>
${btn('inspect', 'View', 'text', 'aria-label="View original message" aria-haspopup="dialog"')}
${btn('retry', 'Retry', '', 'data-item="' + esc(fail.id) + '"')}
</div>`
    : ''
}
<form id="message"><textarea rows="2" aria-label="Message" name="message" placeholder="Write a message…" required>${esc(view.drafts[draftKey(c)])}</textarea>
<div class="row"><small class="hint">Enter to send · Shift + Enter for a new line</small><small class="counter"></small><button class="primary">Send ${icon('send', 17)}</button></div>${errorBox}</form>
<div class="connection">${status(connection())}<span>${view.phase ? '' : 'P0 · '}#${c.id}</span></div></div>`
}</section>
${agent || admin ? `<aside class="context">${details(c)}${history}</aside>` : ''}`;
}
export function waiting(f) {
  let list = queue().filter((c) => !f.cat || categories[c.cat] === f.cat);
  if (f.sort === 'Shortest wait') list.reverse();
  return (
    heading('Waiting queue', 'Choose a conversation to accept.', status(available(user()))) +
    (view.phase
      ? `<form class="filters" id="filter">${select('cat', 'Category', [['', 'All categories'], ...categories], f.cat)}${select('sort', 'Order', ['Longest wait', 'Shortest wait'], f.sort)}</form>`
      : '') +
    (available(user()) !== 'Available'
      ? '<p class="banner">' +
        (mine().length >= 3 ? 'Capacity reached · 3 / 3 active' : 'You must be available to accept work.') +
        '</p>'
      : '') +
    (list.length
      ? table(
          ['Customer', 'Case ID', 'Category', 'Waiting', 'Action'],
          list.map((c) => [
            name(c.customer),
            '#' + c.id,
            categories[c.cat],
            duration(db.now - c.queued),
            btn('accept:' + c.id + ':' + c.queued, 'Accept', 'primary'),
          ]),
        )
      : empty(f.cat ? 'No matching conversations' : 'The queue is clear', 'New enquiries will appear here.'))
  );
}
export function customerHome() {
  const c = active(),
    latest = db.cases.filter((x) => x.customer === view.id && x.ended).sort((a, b) => b.ended - a.ended);
  const total = db.cases.filter((x) => x.customer === view.id).reduce((s, x) => s + unread(x), 0);
  return `<div class="narrow">${heading('Hello, ' + esc(user().name.split(' ')[0]), 'How can we help today?')}
<section class="feature"><div class="symbol">${icon('chat', 28)}</div>
<h2>${c ? categories[c.cat] : 'Start a new enquiry'}</h2>
<p>${c ? '#' + c.id + ' · ' + c.status + (unread(c) ? ' · ' + unread(c) + ' unread' : '') : 'Ask our team about an order, a return or anything else.'}</p>${link(c ? chatPath(c) : 'customer/new', (c ? 'Continue chat' : 'New enquiry') + icon('next'), 'button primary')}</section>
${
  view.phase
    ? `<div class="heading"><h2>Recent conversations</h2>${link('customer/history', 'View history')}</div><p>${total} unread across all conversations</p>${
        latest
          .slice(0, 3)
          .map((x) =>
            link(
              chatPath(x),
              `<span>${categories[x.cat]} ${badge(unread(x))}<small>#${x.id} · ${day(x.ended)}</small></span>${status(x.status)}${icon('next')}`,
              'item',
            ),
          )
          .join('') || empty('No past conversations')
      }`
    : ''
}</div>`;
}
export function enquiry() {
  const c = active(),
    d = view.drafts[view.id + '-new'] || {};
  if (c)
    return empty('You already have a conversation', link(chatPath(c), 'Continue chat', 'button primary'));
  return `<div class="narrow">${link('customer', icon('back') + ' Home', 'inline')}${heading('New enquiry', 'Tell our team what you need help with.')}
<form id="enquiry" class="panel stack">${select('category', 'Category', [['', 'Select a category'], ...categories], d.category, 'required')}
${input('order', 'Order reference (optional)', d.order, 'placeholder="e.g. AU-9874"')}<small>Up to 50 characters</small>
<label>Message<textarea name="body" rows="6" required placeholder="Describe your enquiry…">${esc(d.body)}</textarea></label><small class="counter"></small>
${errorBox}${submit('Send enquiry ' + icon('send'))}</form></div>`;
}
export function historyView(f, num) {
  const cases = db.cases
    .filter((c) => allowed(c) && c.ended && (!f.status || f.status === c.status))
    .sort((a, b) => b.ended - a.ended);
  return (
    heading('Conversation history', 'Your past conversations are read-only.') +
    `<form id="filter" class="filters">${select('status', 'Status', [['', 'All statuses'], 'Closed', ...(user().role === 'Customer' ? ['Cancelled'] : [])], f.status)}</form>` +
    (cases.length
      ? table(
          ['Case', 'Category', 'Status', 'Ended'],
          cases
            .slice(num * 10, num * 10 + 10)
            .map((c) => [
              link(chatPath(c), '#' + c.id + ' · View'),
              categories[c.cat],
              status(c.status),
              dateTime(c.ended),
            ]),
        ) + page(cases.length, 10, num)
      : empty('No conversations here', 'Terminal conversations matching your filter will appear here.'))
  );
}
