(function () {
  'use strict';

  angular.module('studentApp.core').factory('authService', ['$http', '$window', 'API_URL',
    function ($http, $window, API_URL) {
      var TOKEN_KEY = 'sp_token';
      var USER_KEY = 'sp_user';
      var store = $window.localStorage;

      function getUser() {
        try { return JSON.parse(store.getItem(USER_KEY)); } catch (e) { return null; }
      }

      return {
        login: function (credentials) {
          return $http.post(API_URL + '/auth/login', credentials).then(function (res) {
            store.setItem(TOKEN_KEY, res.data.token);
            store.setItem(USER_KEY, JSON.stringify({ name: res.data.name, email: res.data.email, role: res.data.role }));
            return res.data;
          });
        },
        register: function (data) {
          return $http.post(API_URL + '/auth/register', data).then(function (res) { return res.data; });
        },
        logout: function () {
          store.removeItem(TOKEN_KEY);
          store.removeItem(USER_KEY);
        },
        getToken: function () { return store.getItem(TOKEN_KEY); },
        getUser: getUser,
        isLoggedIn: function () { return !!store.getItem(TOKEN_KEY); },
        isTeacher: function () {
          var user = getUser();
          return !!user && user.role === 'Teacher';
        }
      };
    }]);
})();
