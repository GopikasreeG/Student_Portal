(function () {
  'use strict';

  // Dashboard: welcome banner, course statistics, featured and recent courses.
  angular.module('studentApp.core').controller('DashboardController', ['courseService', 'authService', 'apiError',
    function (courseService, authService, apiError) {
      var vm = this;
      var user = authService.getUser() || {};

      vm.name = user.name || '';
      vm.email = user.email || '';
      vm.role = user.role || '';
      vm.firstName = vm.name.trim().split(/\s+/)[0] || 'there';
      vm.initials = vm.name.trim().split(/\s+/).map(function (p) { return p.charAt(0); }).join('').slice(0, 2).toUpperCase() || '?';
      vm.isTeacher = authService.isTeacher(); // role-based UI: only teachers get the "Manage courses" shortcut

      vm.today = new Date();
      vm.courses = [];
      vm.stats = { count: 0, credits: 0, average: 0 };
      vm.featured = [];
      vm.recent = [];
      vm.selected = null;
      vm.error = null;
      vm.loading = true;

      function summarise(courses) {
        var credits = courses.reduce(function (sum, c) { return sum + (Number(c.credits) || 0); }, 0);
        return {
          count: courses.length,
          credits: credits,
          average: courses.length ? Math.round((credits / courses.length) * 10) / 10 : 0
        };
      }

      vm.load = function () {
        return courseService.getAll()
          .then(function (courses) {
            vm.courses = courses;
            vm.stats = summarise(courses);
            vm.featured = courses.slice(0, 2);
            vm.recent = courses.slice()
              .sort(function (a, b) { return new Date(b.createdAt) - new Date(a.createdAt); })
              .slice(0, 3);
            vm.error = null;
          })
          .catch(function (err) { vm.error = apiError(err); })
          .finally(function () { vm.loading = false; });
      };

      vm.view = function (course) { vm.selected = course; };
      vm.close = function () { vm.selected = null; };

      vm.load();
    }]);
})();
