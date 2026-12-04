describe('NavController (sidebar + top bar)', function () {
  var $controller, $location, searchService;

  beforeEach(module('studentApp.core'));

  beforeEach(inject(function (_$controller_, _$location_, _searchService_) {
    $controller = _$controller_;
    $location = _$location_;
    searchService = _searchService_;
  }));

  function create(user, extra) {
    var authMock = angular.extend({
      isLoggedIn: function () { return !!user; },
      getUser: function () { return user; },
      getToken: function () { return null; },
      logout: jasmine.createSpy('logout')
    }, extra);
    return { ctrl: $controller('NavController', { authService: authMock }), auth: authMock };
  }

  it('builds the avatar initials from the user name', function () {
    expect(create({ name: 'John Doe', role: 'Student' }).ctrl.initials()).toBe('JD');
    expect(create({ name: 'Madonna', role: 'Student' }).ctrl.initials()).toBe('M');
    expect(create({ name: 'Mary Jane Watson', role: 'Teacher' }).ctrl.initials()).toBe('MW');
  });

  it('shows "?" when nobody is logged in', function () {
    expect(create(null).ctrl.initials()).toBe('?');
  });

  it('marks the current route as active', function () {
    var ctrl = create({ name: 'A B' }).ctrl;
    $location.path('/courses');

    expect(ctrl.isActive('/courses')).toBe(true);
    expect(ctrl.isActive('/dashboard')).toBe(false);
  });

  it('pressing Enter in the search box opens the Courses page', function () {
    var ctrl = create({ name: 'A B' }).ctrl;
    ctrl.search.q = 'math';

    ctrl.goSearch();

    expect($location.path()).toBe('/courses');
    expect(searchService.state.q).toBe('math'); // the same state the Courses page filters on
  });

  it('logout clears the session and the search text, then returns to login', function () {
    var made = create({ name: 'A B' });
    searchService.state.q = 'physics';

    made.ctrl.logout();

    expect(made.auth.logout).toHaveBeenCalled();
    expect(searchService.state.q).toBe('');
    expect($location.path()).toBe('/login');
  });
});
