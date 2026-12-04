describe('CourseController + courses.html (role-based UI)', function () {
  var $controller, $rootScope, $compile, $templateCache, $q, $window, courseServiceMock;

  var COURSES = [
    { id: 1, title: 'Math', description: 'Algebra', credits: 3 },
    { id: 2, title: 'Physics', description: 'Mechanics', credits: 4 }
  ];

  beforeEach(module('studentApp.core', 'templates'));

  beforeEach(inject(function (_$controller_, _$rootScope_, _$compile_, _$templateCache_, _$q_, _$window_) {
    $controller = _$controller_;
    $rootScope = _$rootScope_;
    $compile = _$compile_;
    $templateCache = _$templateCache_;
    $q = _$q_;
    $window = _$window_;

    courseServiceMock = jasmine.createSpyObj('courseService', ['getAll', 'create', 'update', 'remove']);
    courseServiceMock.getAll.and.returnValue($q.resolve(COURSES));
  }));

  function createController(role) {
    var authMock = {
      isTeacher: function () { return role === 'Teacher'; },
      getToken: function () { return null; },
      logout: angular.noop
    };
    var ctrl = $controller('CourseController', { courseService: courseServiceMock, authService: authMock });
    $rootScope.$digest();
    return ctrl;
  }

  // Renders the REAL views/courses.html with the controller bound as "vm"
  function render(ctrl) {
    var scope = $rootScope.$new();
    scope.vm = ctrl;
    var element = $compile('<div>' + $templateCache.get('views/courses.html') + '</div>')(scope);
    scope.$digest();
    return element[0];
  }

  // ---- Successful API response ----
  it('loads courses from the API on start', function () {
    var ctrl = createController('Student');

    expect(courseServiceMock.getAll).toHaveBeenCalled();
    expect(ctrl.courses.length).toBe(2);
    expect(ctrl.error).toBeNull();
  });

  // ---- Error / failure response ----
  it('shows the server error message when loading fails', function () {
    courseServiceMock.getAll.and.returnValue($q.reject({ status: 500, data: { message: 'A database error occurred.' } }));

    var ctrl = createController('Student');

    expect(ctrl.courses.length).toBe(0);
    expect(ctrl.error).toBe('A database error occurred.');
  });

  it('shows a permission message when the API answers 403', function () {
    courseServiceMock.create.and.callFake(function () { return $q.reject({ status: 403, data: null }); });
    var ctrl = createController('Teacher');
    ctrl.form = { title: 'New', description: '', credits: 2 };

    ctrl.save();
    $rootScope.$digest();

    expect(ctrl.error).toBe('You do not have permission to do that.');
  });

  // ---- Role-based UI visibility ----
  it('Teacher sees the add form and Edit/Delete buttons for every row', function () {
    var el = render(createController('Teacher'));

    expect(el.querySelector('.course-form')).not.toBeNull();
    expect(el.querySelectorAll('.btn-edit').length).toBe(2);
    expect(el.querySelectorAll('.btn-delete').length).toBe(2);
  });

  it('Student sees the course list but NO add form or Edit/Delete buttons', function () {
    var el = render(createController('Student'));

    expect(el.querySelectorAll('.course-row').length).toBe(2);
    expect(el.querySelector('.course-form')).toBeNull();
    expect(el.querySelectorAll('.teacher-only').length).toBe(0);
    expect(el.querySelectorAll('.btn-edit').length).toBe(0);
    expect(el.querySelectorAll('.btn-delete').length).toBe(0);
  });

  // ---- Teacher CRUD behaviour ----
  it('Teacher can create a course and the list is reloaded', function () {
    courseServiceMock.create.and.returnValue($q.resolve({ id: 3 }));
    var ctrl = createController('Teacher');
    ctrl.form = { title: 'Chem', description: 'Org', credits: 3 };

    ctrl.save();
    $rootScope.$digest();

    expect(courseServiceMock.create).toHaveBeenCalledWith({ title: 'Chem', description: 'Org', credits: 3 });
    expect(ctrl.message).toBe('Course added.');
    expect(courseServiceMock.getAll.calls.count()).toBe(2);
  });

  it('Teacher can delete a course after confirming', function () {
    spyOn($window, 'confirm').and.returnValue(true);
    courseServiceMock.remove.and.returnValue($q.resolve());
    var ctrl = createController('Teacher');

    ctrl.remove(COURSES[0]);
    $rootScope.$digest();

    expect(courseServiceMock.remove).toHaveBeenCalledWith(1);
    expect(ctrl.message).toBe('Course deleted.');
  });

  it('does not delete when the teacher cancels the confirmation', function () {
    spyOn($window, 'confirm').and.returnValue(false);
    var ctrl = createController('Teacher');

    ctrl.remove(COURSES[0]);

    expect(courseServiceMock.remove).not.toHaveBeenCalled();
  });
});

describe('Courses page search filter (top-bar search box)', function () {
  var $controller, $rootScope, $compile, $templateCache, $q, searchService;

  beforeEach(module('studentApp.core', 'templates'));

  beforeEach(inject(function (_$controller_, _$rootScope_, _$compile_, _$templateCache_, _$q_, _searchService_) {
    $controller = _$controller_;
    $rootScope = _$rootScope_;
    $compile = _$compile_;
    $templateCache = _$templateCache_;
    $q = _$q_;
    searchService = _searchService_;
    searchService.state.q = '';
  }));

  function renderPage() {
    var courseServiceMock = jasmine.createSpyObj('courseService', ['getAll']);
    courseServiceMock.getAll.and.returnValue($q.resolve([
      { id: 1, title: 'Math', description: 'Algebra', credits: 3 },
      { id: 2, title: 'Physics', description: 'Mechanics', credits: 4 }
    ]));
    var authMock = { isTeacher: function () { return false; }, getToken: function () { return null; }, logout: angular.noop };
    var ctrl = $controller('CourseController', { courseService: courseServiceMock, authService: authMock });
    $rootScope.$digest();

    var scope = $rootScope.$new();
    scope.vm = ctrl;
    var element = $compile('<div>' + $templateCache.get('views/courses.html') + '</div>')(scope);
    scope.$digest();
    return { el: element[0], scope: scope };
  }

  it('shows every course when the search box is empty', function () {
    expect(renderPage().el.querySelectorAll('.course-row').length).toBe(2);
  });

  it('shows only matching courses when text is typed in the search box', function () {
    var page = renderPage();

    searchService.state.q = 'phys';
    page.scope.$digest();

    var rows = page.el.querySelectorAll('.course-row');
    expect(rows.length).toBe(1);
    expect(rows[0].textContent).toContain('Physics');
  });

  it('shows a friendly message when nothing matches', function () {
    var page = renderPage();

    searchService.state.q = 'zzz';
    page.scope.$digest();

    expect(page.el.querySelectorAll('.course-row').length).toBe(0);
    expect(page.el.textContent).toContain('No courses match your search.');
  });
});
