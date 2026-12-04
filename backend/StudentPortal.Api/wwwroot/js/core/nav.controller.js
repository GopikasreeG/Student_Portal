(function () {
  'use strict';

  // Controls the sidebar + top bar (user chip, search box, logout).
  angular.module('studentApp.core').controller('NavController', ['$location', 'authService', 'searchService',
    function ($location, authService, searchService) {
      var vm = this;

      vm.isLoggedIn = authService.isLoggedIn;
      vm.user = authService.getUser;
      vm.search = searchService.state;

      vm.initials = function () {
        var user = authService.getUser();
        if (!user || !user.name) { return '?'; }
        var parts = user.name.trim().split(/\s+/);
        var first = parts[0].charAt(0);
        var last = parts.length > 1 ? parts[parts.length - 1].charAt(0) : '';
        return (first + last).toUpperCase();
      };

      vm.isActive = function (path) { return $location.path() === path; };

      // Pressing Enter in the search box shows the filtered Courses page
      vm.goSearch = function () { $location.path('/courses'); };

      vm.logout = function () {
        authService.logout();
        searchService.state.q = '';
        $location.path('/login');
      };
    }]);
})();
