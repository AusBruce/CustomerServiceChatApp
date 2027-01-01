// Isolated verification branch only. Use the generated loopback certificate and two clean sessions.
const { chromium } = require('playwright-core');
const { createHash, randomBytes, X509Certificate } = require('node:crypto');
const fs = require('node:fs');
const path = require('node:path');
const origin = 'https://localhost:5001';
const dir = 'client/dist/verification/browser';
const files = new Set(fs.readdirSync(dir, {recursive:true})
  .filter(name => fs.statSync(path.join(dir, name)).isFile()));
let stage = 'initialization';

async function signIn(browser, username, width) {
  stage = 'registration';
  const page = await browser.newPage({viewport:{width,height:900}});
  // Playwright fulfills the document in memory. Chrome requires permission for its loopback socket.
  await page.context().grantPermissions(['local-network-access'], {origin});
  page.setDefaultTimeout(15000);
  await page.route('**/*', route => {
    const request = route.request();
    const url = new URL(request.url());
    if (url.origin !== origin) return route.abort();
    const file = url.pathname.slice(1);
    if (files.has(file)) return route.fulfill({path:path.join(dir,file)});
    if (file.startsWith('api/') || file.startsWith('hubs/')) return route.continue();
    if (request.isNavigationRequest()) return route.fulfill({path:path.join(dir,'index.html')});
    return route.abort();
  });
  await page.goto(origin);
  const password = randomBytes(2).toString('hex') + 'Az1!';
  const registered = await page.evaluate(async body => {
    const response = await fetch('/api/account/register', {
      method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(body)
    });
    return response.status;
  }, {username,password,knownAs:username,city:'City',country:'Country',gender:'test',dateOfBirth:'1990-01-01'});
  if (registered !== 200) throw new Error();
  stage = 'browser sign-in';
  await page.locator('input[name=username]').fill(username);
  await page.locator('input[name=password]').fill(password);
  await page.locator('nav button[type=submit]').click();
  await page.waitForURL('**/members');
  await page.locator('a[href="/messages"]').waitFor();
  return page;
}

async function thread(page, peer, expected) {
  const viewport = page.viewportSize().width + 'px';
  stage = viewport + ' restored session and peer profile';
  let confirmMessage;
  const delivered = new Promise(resolve => { confirmMessage = resolve; });
  let messageSocket = false;
  let groupReceived = false;
  const history = new Promise(resolve => {
    page.on('websocket', socket => {
      if (new URL(socket.url()).pathname === '/hubs/message') {
        messageSocket = true;
        socket.on('framereceived', frame => {
          for (const record of String(frame.payload).split('\x1e').filter(Boolean)) {
            const event = JSON.parse(record);
            if (event.target === 'UpdatedGroup') groupReceived = true;
            if (event.target === 'ReceiveMessageThread') resolve();
            if (event.target === 'NewMessage' && event.arguments[0].content === expected) confirmMessage();
          }
        });
      }
    });
  });
  const deepLink = !expected;
  await page.goto(origin + '/members/' + peer + (deepLink ? '?tab=Messages' : ''));
  await page.getByText('Online now').waitFor();
  if (!deepLink) {
    stage = viewport + ' Message click';
    const button = page.getByRole('button',{name:'Message', exact:true});
    try {
      await button.click();
    } catch (error) {
      if (error.message.includes('intercepts pointer events')) stage += ' intercepted';
      throw error;
    }
  }
  try {
    await withinTimeout(history);
  } catch (error) {
    stage = viewport + (deepLink ? ' direct link' : ' shortcut') +
      (!messageSocket ? ' opening socket' : groupReceived ? ' history after group' : ' joining group');
    throw error;
  }
  return {delivered};
}

async function withinTimeout(check) {
  let timeout;
  try {
    await Promise.race([check, new Promise((_,reject) => {timeout = setTimeout(reject,15000);})]);
  } finally {
    clearTimeout(timeout);
  }
}

async function main() {
  const cert = new X509Certificate(fs.readFileSync('client/ssl/localhost.pem'));
  const pin = createHash('sha256').update(cert.publicKey.export({type:'spki',format:'der'})).digest('base64');
  const browser = await chromium.launch({channel:'chrome', headless:true, chromiumSandbox:true,
    args:['--ignore-certificate-errors-spki-list=' + pin]});
  try {
    const first = await signIn(browser,'first',1366);
    const second = await signIn(browser,'second',390);
    const content = randomBytes(12).toString('hex');
    const a = await thread(first,'second',content);
    const b = await thread(second,'first',content);
    stage = 'two-client delivery';
    await first.locator('input[name=messageContent]').fill(content);
    await first.getByRole('button',{name:'Send', exact:true}).click();
    await withinTimeout(Promise.all([a.delivered, b.delivered]));
    for (const page of [first,second]) await page.getByText(content,{exact:true}).waitFor();
    stage = '390px Interests navigation after delivery';
    await second.locator('tabset .nav-link', {hasText:'Interests'}).click();
    await second.waitForURL('**/members/first?tab=Interests');
    await thread(second,'first');
    stage = 'reloaded conversation';
    await second.getByText(content,{exact:true}).waitFor();
    console.log('Browser WebSocket verification passed: login, presence, delivery, reload on SQL Server');
  } finally {
    await browser.close();
  }
}
main().catch(() => { console.error('Browser check failed during ' + stage); process.exitCode = 1; });
