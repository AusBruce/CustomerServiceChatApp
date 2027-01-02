const path = require('node:path');

module.exports = config => config.set({
  frameworks: ['jasmine'],
  plugins: [
    require('karma-jasmine'),
    require('karma-chrome-launcher'),
    require('karma-coverage')
  ],
  reporters: ['progress', 'coverage'],
  failOnEmptyTestSuite: true,
  coverageReporter: {
    dir: path.join(__dirname, 'coverage', 'client'),
    subdir: '.',
    reporters: [{ type: 'lcovonly' }, { type: 'text-summary' }]
  }
});
