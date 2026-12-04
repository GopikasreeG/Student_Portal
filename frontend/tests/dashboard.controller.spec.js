describe('DashboardController + dashboard.html', function () {
  var $controller, $rootScope, $compile, $templateCache, $q, courseServiceMock;

  var COURSES = [
    { id: 1, title: 'Math',    description: 'Algebra',     credits: 4, createdAt: '2026-01-01T00:00:00Z' },
    { id: 2, title: 'CS',      description: 'Programming', credits: 3, createdAt: '2026-03-01T00:00:00Z' },
    { id: 3, title: 'Physics', description: 'Mechanics',   credits: 3, createdAt: '2026-02-01T00:00:00Z' }
  ];

  beforeEach(module('studentApp.core', 'templates'));

  beforeEach(inject(function (_$controller_, _$rootScope_, _$compile_, _$templateCache_, _$q_) {
    $controller = _$controller_;
    $rootScope = _$rootScope_;
    $compile = _$compile_;
    $templateCache = _$templateCache_;
    $q = _$q_;

    courseServiceMock = jasmine.createSpyObj('courseService', ['getAll']);
    courseServiceMock.getAll.and.returnValue($q.resolve(COURSES));
  }));

  function createController(role) {
    var authMock = {
      isTeacher: function () { return role === 'Teacher'; },
      getUser: function () { return { name: 'John Doe', email: 'john@x.com', role: role }; },
      getToken: function () { return null; },
      logout: angular.noop
    };
    var ctrl = $controller('DashboardController', { courseService: courseServiceMock, authService: authMock });
    $rootScope.$digest();
    return ctrl;
  }

  // Renders the REAL views/dashboard.html with the controller bound as "vm"
  function render(ctrl) {
    var scope = $rootScope.$new();
    scope.vm = ctrl;
    var element = $compile('<div>' + $templateCache.get('views/dashboard.html') + '</div>')(scope);
    scope.$digest();
    return element[0];
  }

  // ---- Successful API response ----
  it('calculates the overview statistics from the API data', function () {
    var ctrl = createController('Student');

    expect(ctrl.stats.count).toBe(3);
    expect(ctrl.stats.credits).toBe(10);
    expect(ctrl.stats.average).toBe(3.3);
    expect(ctrl.loading).toBe(false);
  });

  it('features the first two courses and lists the newest courses first', function () {
    var ctrl = createController('Student');

    expect(ctrl.featured.map(function (c) { return c.title; })).toEqual(['Math', 'CS']);
    expect(ctrl.recent.map(function (c) { return c.title; })).toEqual(['CS', 'Physics', 'Math']);
  });

  it('greets the user by first name and shows initials', function () {
    var ctrl = createController('Student');

    expect(ctrl.firstName).toBe('John');
    expect(ctrl.initials).toBe('JD');
    expect(render(ctrl).querySelector('h1').textContent).toContain('Welcome back, John!');
  });

  it('handles an empty course list (average is 0, no division by zero)', function () {
    courseServiceMock.getAll.and.returnValue($q.resolve([]));

    var ctrl = createController('Student');

    expect(ctrl.stats).toEqual({ count: 0, credits: 0, average: 0 });
    expect(ctrl.featured.length).toBe(0);
  });

  // ---- Error / failure response ----
  it('shows the server error message when loading fails', function () {
    courseServiceMock.getAll.and.callFake(function () {
      return $q.reject({ status: 500, data: { message: 'A database error occurred.' } });
    });

    var ctrl = createController('Student');

    expect(ctrl.error).toBe('A database error occurred.');
    expect(ctrl.courses.length).toBe(0);
    expect(ctrl.loading).toBe(false);
  });

  // ---- Role-based UI visibility (unchanged rule: Teacher gets extra controls) ----
  it('Teacher sees the "Manage courses" shortcut', function () {
    var el = render(createController('Teacher'));

    expect(el.querySelectorAll('.teacher-only').length).toBe(1);
  });

  it('Student does NOT see the teacher shortcut', function () {
    var el = render(createController('Student'));

    expect(el.querySelectorAll('.teacher-only').length).toBe(0);
  });

  // ---- Course details dialog ----
  it('opens and closes the course details dialog', function () {
    var ctrl = createController('Student');

    ctrl.view(COURSES[1]);
    expect(ctrl.selected.title).toBe('CS');
    expect(render(ctrl).querySelector('.modal')).not.toBeNull();

    ctrl.close();
    expect(ctrl.selected).toBeNull();
    expect(render(ctrl).querySelector('.modal')).toBeNull();
  });
});
