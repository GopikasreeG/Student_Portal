(function () {
  'use strict';

  // Shared state for the search box in the top bar (used to filter the Courses page).
  angular.module('studentApp.core').factory('searchService', function () {
    return { state: { q: '' } };
  });
})();
