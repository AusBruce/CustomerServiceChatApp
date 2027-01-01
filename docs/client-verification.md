# Client baseline checks

[CS-014](https://github.com/AusBruce/CustomerServiceChatApp/issues/30) and the client portion of [CS-011](https://github.com/AusBruce/CustomerServiceChatApp/issues/31) exercise the existing Angular app. Use the locked dependencies in an isolated environment with Node 20.20.2, bundled npm 10.8.2 and sandboxed Chrome. Both Angular 17 and Node 20 are retired. See the [migration checkpoints](architecture/migration-strategy.md) before changing versions.

## Reproduce

From the repository root, run the following in a clean checkout. Set `CHROME_BIN` to the installed browser executable if automatic discovery fails.

```sh
cd client
export NG_CLI_ANALYTICS=false
npm ci --no-audit --no-fund
node_modules/.bin/tsc -p tsconfig.app.json --noEmit
node_modules/.bin/tsc -p tsconfig.spec.json --noEmit
npm run build -- --configuration production --output-path dist/verification
npm run test:ci
test -s coverage/client/lcov.info
```

The explicit output path protects the historical bundle in `API/wwwroot`. That bundle still contains the original login logger. Use [the development client](../client/README.md) with fresh disposable credentials only. The build retains Bootswatch's Ubuntu stylesheet import for the browser and skips its Google Fonts fetch during compilation. Offline browsers can use the existing fallback fonts.

## Rehearsal on 1 January 2027

The baseline at `6285418` reproduced TS2339 on the missing scaffold title, three import casing warnings and a production failure fetching the external stylesheet. Before removing the login model log, the console assertion alone failed in Chrome, with three other specs passing.

The corrected source passed both TypeScript checks and the production build (1.23 MB initial output) on macOS arm64 with a clean cached install using the commands above plus `--offline` on `npm ci`. Chrome Headless 159 discovered and executed four specs. All four passed. They cover the public form, restored member links, moderator link and form submission with a stubbed account service. These navigation checks cannot establish server authorisation.

Karma reported 56/471 instrumented lines (11.88%), 79/525 statements, 3/93 branches and 9/208 functions. The LCOV paths are relative to `client/` and cover the modules loaded by the spec. Review changed executable lines against this report and add positive and failure cases for changed behaviour. Flag missing files or unmeasured paths explicitly. Keep server coverage separate.

A second copy with every spec temporarily marked pending printed `0 SUCCESS` and exited 1 as required by `failOnEmptyTestSuite`. A non-empty LCOV file alone cannot prove that tests ran.

The clean case-sensitive Linux arm64 rehearsal used a disposable non-root `node:20.20.2-bookworm-slim` container at `sha256:2cf067cfed83d5ea958367df9f966191a942351a2df77d6f0193e162b5febfc0`. Only source, manifests and build/test configuration were copied into its filesystem. Only the correctly cased helper path resolved. Locked installation (929 packages), both TypeScript checks and the production build passed, with the same initial bundle filenames as macOS. Linux Chrome results require the verification workflow.
