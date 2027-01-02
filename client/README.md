# Client

Use an isolated Node 24.24.0 installation with npm 11.21.3. The lock selects Angular 22, TypeScript 6 and the matching Material and CDK versions. The legacy screens keep their Bootstrap styles. Material is available for future work without a global theme or reset.

## Verify a checkout

Run these commands in `client` with Chrome installed.

```sh
npm ci --no-audit --no-fund
npm ls --all
node_modules/.bin/tsc -p tsconfig.app.json --noEmit
node_modules/.bin/tsc -p tsconfig.spec.json --noEmit
npm run build -- --configuration production --output-path dist/verification
npm run test:ci
npm audit
```

The default `npm run build` writes to `dist/client/browser`. The verification command writes to `dist/verification/browser`. Both keep generated assets outside tracked `API/wwwroot`. Keep the adjacent third-party notices with the build. Do not distribute intermediate migration checkpoints.

The Angular application builder runs Jasmine with Karma in Chrome Headless. The CI test command rejects empty suites and writes `coverage/client/lcov.info`. See [client verification](../docs/client-verification.md) for the repository coverage report. Use `npm test` for watch mode.

## Run locally

Prepare [local HTTPS](../docs/security/local-configuration.md) with fresh development material and use only the disposable API fixture. Run `npm start` and open `https://localhost:4200/`. Stop with Ctrl+C.

Use `npm run ng -- help` for the local CLI. See the [Angular CLI reference](https://angular.dev/cli) and [version matrix](https://angular.dev/reference/versions).
