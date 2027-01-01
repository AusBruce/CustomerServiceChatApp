const path = require('node:path');

module.exports = config => config.set({
  frameworks: ['jasmine', '@angular-devkit/build-angular'],
  plugins: [
    require('karma-jasmine'),
    require('karma-chrome-launcher'),
    require('karma-coverage'),
    require('@angular-devkit/build-angular/plugins/karma')
  ],
  reporters: ['progress', 'coverage'],
  failOnEmptyTestSuite: true,
  coverageReporter: {
    dir: path.join(__dirname, 'coverage', 'client'),
    subdir: '.',
    reporters: [{ type: 'lcovonly' }, { type: 'text-summary' }]
  }
});
