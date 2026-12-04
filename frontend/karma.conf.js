var WWWROOT = '../backend/StudentPortal.Api/wwwroot/';

module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine'],
    files: [
      'node_modules/angular/angular.js',
      'node_modules/angular-mocks/angular-mocks.js',
      WWWROOT + 'js/core/core.module.js',
      WWWROOT + 'js/core/*.js',
      WWWROOT + 'views/*.html',
      'tests/*.spec.js'
    ],
    preprocessors: {
      '../backend/StudentPortal.Api/wwwroot/views/*.html': ['ng-html2js']
    },
    ngHtml2JsPreprocessor: {
      cacheIdFromPath: function (filepath) { return filepath.replace(/^.*wwwroot\//, ''); },
      moduleName: 'templates'
    },
    reporters: ['progress'],
    browsers: ['ChromeHeadless'],
    singleRun: true
  });
};
