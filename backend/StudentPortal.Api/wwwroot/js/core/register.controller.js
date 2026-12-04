(function () {
  'use strict';

  angular.module('studentApp.core').controller('RegisterController', ['$location', '$filter', 'authService', 'apiError',
    function ($location, $filter, authService, apiError) {
      var vm = this;
      vm.form = { name: '', dob: null, designation: 'Student', email: '', password: '', confirm: '' };
      vm.error = null;
      vm.busy = false;

      vm.submit = function () {
        vm.error = null;
        if (vm.form.password !== vm.form.confirm) {
          vm.error = 'Passwords do not match.';
          return;
        }
        vm.busy = true;
        authService.register({
          name: vm.form.name,
          dateOfBirth: $filter('date')(vm.form.dob, 'yyyy-MM-dd'),
          designation: vm.form.designation,
          email: vm.form.email,
          password: vm.form.password
        })
          .then(function () { $location.path('/login'); })
          .catch(function (err) { vm.error = apiError(err); })
          .finally(function () { vm.busy = false; });
      };
    }]);
})();
