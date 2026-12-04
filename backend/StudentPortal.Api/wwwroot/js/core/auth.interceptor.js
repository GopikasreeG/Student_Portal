(function () {
  'use strict';

  // Attaches "Authorization: Bearer <jwt>" to API calls; logs out and redirects on 401.
  // $injector is used lazily to avoid a circular dependency ($http -> interceptor -> authService -> $http).
  angular.module('studentApp.core').factory('authInterceptor', ['$q', '$injector', '$location', 'API_URL',
    function ($q, $injector, $location, API_URL) {
      return {
        request: function (config) {
          var token = $injector.get('authService').getToken();
          if (token && config.url && config.url.indexOf(API_URL) === 0) {
            config.headers = config.headers || {};
            config.headers.Authorization = 'Bearer ' + token;
          }
          return config;
        },
        responseError: function (rejection) {
          var isLoginCall = rejection.config && rejection.config.url &&
            rejection.config.url.indexOf('/auth/login') !== -1;
          if (rejection.status === 401 && !isLoginCall) {
            $injector.get('authService').logout();
            $location.path('/login');
          }
          return $q.reject(rejection);
        }
      };
    }]);
})();
