(function () {
  'use strict';

  angular.module('studentApp.core').factory('courseService', ['$http', 'API_URL',
    function ($http, API_URL) {
      var url = API_URL + '/courses';
      function data(res) { return res.data; }

      return {
        getAll:  function ()         { return $http.get(url).then(data); },
        getById: function (id)       { return $http.get(url + '/' + id).then(data); },
        create:  function (course)   { return $http.post(url, course).then(data); },
        update:  function (id, course) { return $http.put(url + '/' + id, course).then(data); },
        remove:  function (id)       { return $http.delete(url + '/' + id).then(data); }
      };
    }]);
})();
