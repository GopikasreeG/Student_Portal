describe('authService', function () {
  var authService, $httpBackend, $window, $location;

  beforeEach(module('studentApp.core'));

  beforeEach(inject(function (_authService_, _$httpBackend_, _$window_, _$location_) {
    authService = _authService_;
    $httpBackend = _$httpBackend_;
    $window = _$window_;
    $location = _$location_;
    $window.localStorage.clear();
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    $window.localStorage.clear();
  });

  it('stores the token and user after a successful teacher login', function () {
    $httpBackend.expectPOST('/api/auth/login', { email: 't@x.com', password: 'pw' })
      .respond(200, { token: 'abc', name: 'Tina', email: 't@x.com', role: 'Teacher' });

    var result;
    authService.login({ email: 't@x.com', password: 'pw' }).then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.token).toBe('abc');
    expect(authService.getToken()).toBe('abc');
    expect(authService.isLoggedIn()).toBe(true);
    expect(authService.isTeacher()).toBe(true);
  });

  it('reports a student as logged in but NOT a teacher', function () {
    $httpBackend.expectPOST('/api/auth/login')
      .respond(200, { token: 'abc', name: 'Sam', email: 's@x.com', role: 'Student' });

    authService.login({ email: 's@x.com', password: 'pw' });
    $httpBackend.flush();

    expect(authService.isLoggedIn()).toBe(true);
    expect(authService.isTeacher()).toBe(false);
  });

  it('rejects and stores nothing when login fails with 401', function () {
    $httpBackend.expectPOST('/api/auth/login').respond(401, { message: 'Invalid email or password.' });

    var error;
    authService.login({ email: 'x@x.com', password: 'bad' }).catch(function (e) { error = e; });
    $httpBackend.flush();

    expect(error.status).toBe(401);
    expect(error.data.message).toBe('Invalid email or password.');
    expect(authService.getToken()).toBeNull();
    expect(authService.isLoggedIn()).toBe(false);
  });

  it('clears the session on logout', function () {
    $window.localStorage.setItem('sp_token', 'abc');
    $window.localStorage.setItem('sp_user', JSON.stringify({ role: 'Teacher' }));

    authService.logout();

    expect(authService.isLoggedIn()).toBe(false);
    expect(authService.isTeacher()).toBe(false);
  });

  it('posts registration data and returns the API response', function () {
    var body = { name: 'A', dateOfBirth: '2000-01-01', designation: 'Student', email: 'a@x.com', password: 'Password1' };
    $httpBackend.expectPOST('/api/auth/register', body).respond(201, { message: 'Account created.', id: 3 });

    var result;
    authService.register(body).then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.id).toBe(3);
  });
});

describe('authInterceptor', function () {
  var $http, $httpBackend, $window, $location;

  beforeEach(module('studentApp.core'));

  beforeEach(inject(function (_$http_, _$httpBackend_, _$window_, _$location_) {
    $http = _$http_;
    $httpBackend = _$httpBackend_;
    $window = _$window_;
    $location = _$location_;
    $window.localStorage.clear();
  }));

  afterEach(function () { $window.localStorage.clear(); });

  it('adds the Bearer token to API requests', function () {
    $window.localStorage.setItem('sp_token', 'tok123');
    $httpBackend.expectGET('/api/courses', function (headers) {
      return headers.Authorization === 'Bearer tok123';
    }).respond(200, []);

    $http.get('/api/courses');
    $httpBackend.flush();
  });

  it('does not add a token when the user is logged out', function () {
    $httpBackend.expectGET('/api/courses', function (headers) {
      return headers.Authorization === undefined;
    }).respond(200, []);

    $http.get('/api/courses');
    $httpBackend.flush();
  });

  it('logs out and redirects to /login on a 401 response', function () {
    $window.localStorage.setItem('sp_token', 'expired');
    $httpBackend.expectGET('/api/courses').respond(401, {});

    $http.get('/api/courses').catch(angular.noop);
    $httpBackend.flush();

    expect($window.localStorage.getItem('sp_token')).toBeNull();
    expect($location.path()).toBe('/login');
  });
});
