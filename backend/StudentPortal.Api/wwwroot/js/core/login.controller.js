(function () {
  'use strict';

  angular.module('studentApp.core').controller('LoginController', ['$location', 'authService', 'apiError',
    function ($location, authService, apiError) {
      var vm = this;
      vm.credentials = { email: '', password: '' };
      vm.error = null;
      vm.busy = false;

      vm.submit = function () {
        vm.error = null;
        vm.busy = true;
        authService.login(vm.credentials)
          .then(function () { $location.path('/dashboard'); })
          .catch(function (err) { vm.error = apiError(err); })
          .finally(function () { vm.busy = false; });
      };
    }]);
})();
