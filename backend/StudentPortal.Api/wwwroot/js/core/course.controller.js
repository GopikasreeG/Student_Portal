(function () {
  'use strict';

  angular.module('studentApp.core').controller('CourseController', ['$window', 'courseService', 'authService', 'apiError', 'searchService',
    function ($window, courseService, authService, apiError, searchService) {
      var vm = this;

      vm.search = searchService.state; // text typed in the top-bar search box filters the table

      vm.courses = [];
      vm.error = null;
      vm.message = null;
      vm.editingId = null;
      vm.form = { title: '', description: '', credits: 3 };
      vm.isTeacher = authService.isTeacher(); // drives role-based UI (Student = read only, Teacher = CRUD)

      function reset() {
        vm.editingId = null;
        vm.form = { title: '', description: '', credits: 3 };
      }

      function fail(err) { vm.message = null; vm.error = apiError(err); }

      vm.load = function () {
        return courseService.getAll()
          .then(function (courses) { vm.courses = courses; vm.error = null; })
          .catch(fail);
      };

      vm.edit = function (course) {
        vm.editingId = course.id;
        vm.form = { title: course.title, description: course.description, credits: course.credits };
      };

      vm.cancel = reset;

      vm.save = function () {
        vm.error = null;
        var request = vm.editingId
          ? courseService.update(vm.editingId, vm.form)
          : courseService.create(vm.form);

        return request
          .then(function () {
            vm.message = vm.editingId ? 'Course updated.' : 'Course added.';
            reset();
            return vm.load();
          })
          .catch(fail);
      };

      vm.remove = function (course) {
        if (!$window.confirm('Delete "' + course.title + '"?')) { return; }
        return courseService.remove(course.id)
          .then(function () { vm.message = 'Course deleted.'; return vm.load(); })
          .catch(fail);
      };

      vm.load();
    }]);
})();
