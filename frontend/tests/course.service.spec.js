describe('courseService', function () {
  var courseService, $httpBackend;

  beforeEach(module('studentApp.core'));

  beforeEach(inject(function (_courseService_, _$httpBackend_) {
    courseService = _courseService_;
    $httpBackend = _$httpBackend_;
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
  });

  // ---- Successful API response handling ----
  it('getAll returns the list of courses on success', function () {
    $httpBackend.expectGET('/api/courses').respond(200, [{ id: 1, title: 'Math' }, { id: 2, title: 'Physics' }]);

    var result;
    courseService.getAll().then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.length).toBe(2);
    expect(result[0].title).toBe('Math');
  });

  it('create POSTs the course body and returns the created course', function () {
    var body = { title: 'Chem', description: 'Org', credits: 3 };
    $httpBackend.expectPOST('/api/courses', body).respond(201, { id: 9, title: 'Chem' });

    var result;
    courseService.create(body).then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.id).toBe(9);
  });

  it('update PUTs to /api/courses/{id}', function () {
    var body = { title: 'Chem 2', description: '', credits: 4 };
    $httpBackend.expectPUT('/api/courses/9', body).respond(204);

    courseService.update(9, body);
    $httpBackend.flush();
  });

  it('remove sends DELETE to /api/courses/{id}', function () {
    $httpBackend.expectDELETE('/api/courses/9').respond(204);

    courseService.remove(9);
    $httpBackend.flush();
  });

  // ---- Error / failure response handling ----
  it('getAll rejects with the server error on a 500 response', function () {
    $httpBackend.expectGET('/api/courses').respond(500, { message: 'A database error occurred.' });

    var error;
    courseService.getAll().catch(function (e) { error = e; });
    $httpBackend.flush();

    expect(error.status).toBe(500);
    expect(error.data.message).toBe('A database error occurred.');
  });

  it('create rejects with 403 when a student tries to create a course', function () {
    $httpBackend.expectPOST('/api/courses').respond(403, {});

    var error;
    courseService.create({ title: 'X', credits: 1 }).catch(function (e) { error = e; });
    $httpBackend.flush();

    expect(error.status).toBe(403);
  });

  it('getById rejects with 404 when the course does not exist', function () {
    $httpBackend.expectGET('/api/courses/99').respond(404, { message: 'Course 99 was not found.' });

    var error;
    courseService.getById(99).catch(function (e) { error = e; });
    $httpBackend.flush();

    expect(error.status).toBe(404);
  });
});
