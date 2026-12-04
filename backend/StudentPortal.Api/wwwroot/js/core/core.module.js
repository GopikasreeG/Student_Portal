(function () {
  'use strict';

  angular.module('studentApp.core', [])
    .constant('API_URL', '/api')
    .config(['$httpProvider', function ($httpProvider) {
      $httpProvider.interceptors.push('authInterceptor');
    }]);
})();
