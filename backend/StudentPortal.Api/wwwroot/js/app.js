(function () {
  'use strict';

  // Main module: routing + route guard on top of the core module (services/controllers).
  angular.module('studentApp', ['ngRoute', 'studentApp.core'])
    .config(['$routeProvider', function ($routeProvider) {
      $routeProvider
        .when('/login',    { templateUrl: 'views/login.html',    controller: 'LoginController',    controllerAs: 'vm' })
        .when('/register', { templateUrl: 'views/register.html', controller: 'RegisterController', controllerAs: 'vm' })
        .when('/dashboard', { templateUrl: 'views/dashboard.html', controller: 'DashboardController', controllerAs: 'vm', requiresAuth: true })
        .when('/courses',  { templateUrl: 'views/courses.html',  controller: 'CourseController',   controllerAs: 'vm', requiresAuth: true })
        .otherwise({ redirectTo: '/dashboard' });
    }])
    .run(['$rootScope', '$location', 'authService', function ($rootScope, $location, authService) {
      $rootScope.$on('$routeChangeStart', function (event, next) {
        if (next && next.requiresAuth && !authService.isLoggedIn()) {
          $location.path('/login');
        }
      });
    }]);
})();
