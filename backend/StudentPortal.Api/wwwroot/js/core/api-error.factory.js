(function () {
  'use strict';

  // Turns any failed $http response into a user-friendly message string.
  angular.module('studentApp.core').factory('apiError', function () {
    return function (response) {
      if (!response) { return 'Something went wrong.'; }
      if (response.status === -1 || response.status === 0) { return 'Cannot reach the server.'; }
      var data = response.data;
      if (data) {
        if (data.message) { return data.message; }
        if (data.errors) {
          var keys = Object.keys(data.errors);
          if (keys.length && data.errors[keys[0]].length) { return data.errors[keys[0]][0]; }
        }
        if (data.title) { return data.title; }
      }
      if (response.status === 403) { return 'You do not have permission to do that.'; }
      return 'Something went wrong.';
    };
  });
})();
