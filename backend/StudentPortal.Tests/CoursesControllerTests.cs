using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StudentPortal.Api.Controllers;
using StudentPortal.Api.Data;
using StudentPortal.Api.Models;

namespace StudentPortal.Tests;

public class CoursesControllerTests
{
    private readonly Mock<ICourseRepository> _repo = new();

    private CoursesController CreateSut() => new(_repo.Object, NullLogger<CoursesController>.Instance);

    private static Course Sample(int id = 1) =>
        new() { Id = id, Title = "Mathematics", Description = "Algebra", Credits = 3 };

    private static CourseRequest ValidRequest() =>
        new() { Title = "Physics", Description = "Mechanics", Credits = 4 };

    // ---------- READ: valid inputs ----------
    [Fact]
    public async Task GetAll_ReturnsOk_WithAllCourses()
    {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { Sample(1), Sample(2) });

        var result = await CreateSut().GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var courses = Assert.IsAssignableFrom<IEnumerable<Course>>(ok.Value);
        Assert.Equal(2, courses.Count());
    }

    [Fact]
    public async Task GetById_ExistingCourse_ReturnsOk()
    {
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(Sample(1));

        var result = await CreateSut().GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Mathematics", Assert.IsType<Course>(ok.Value).Title);
    }

    // ---------- Edge cases: null / invalid / missing ----------
    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);

        var result = await CreateSut().GetById(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task GetById_NonPositiveId_ReturnsBadRequest_AndNeverHitsRepository(int id)
    {
        var result = await CreateSut().GetById(id);

        Assert.IsType<BadRequestObjectResult>(result);
        _repo.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Create_NullRequest_ReturnsBadRequest()
    {
        var result = await CreateSut().Create(null!);

        Assert.IsType<BadRequestObjectResult>(result);
        _repo.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_BlankTitle_ReturnsBadRequest(string title)
    {
        var request = ValidRequest();
        request.Title = title;

        var result = await CreateSut().Create(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    // ---------- CREATE / UPDATE / DELETE: valid inputs ----------
    [Fact]
    public async Task Create_ValidRequest_ReturnsCreated_WithNewId()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Course>())).ReturnsAsync(42);

        var result = await CreateSut().Create(ValidRequest());

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(42, Assert.IsType<Course>(created.Value).Id);
        _repo.Verify(r => r.CreateAsync(It.Is<Course>(c => c.Title == "Physics" && c.Credits == 4)), Times.Once);
    }

    [Fact]
    public async Task Update_ExistingCourse_ReturnsNoContent()
    {
        _repo.Setup(r => r.UpdateAsync(It.Is<Course>(c => c.Id == 3))).ReturnsAsync(true);

        var result = await CreateSut().Update(3, ValidRequest());

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Update_UnknownCourse_ReturnsNotFound()
    {
        _repo.Setup(r => r.UpdateAsync(It.IsAny<Course>())).ReturnsAsync(false);

        var result = await CreateSut().Update(3, ValidRequest());

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingCourse_ReturnsNoContent()
    {
        _repo.Setup(r => r.DeleteAsync(5)).ReturnsAsync(true);

        var result = await CreateSut().Delete(5);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_UnknownCourse_ReturnsNotFound()
    {
        _repo.Setup(r => r.DeleteAsync(5)).ReturnsAsync(false);

        var result = await CreateSut().Delete(5);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ---------- Exception handling: SqlException ----------
    [Fact]
    public async Task GetAll_WhenSqlException_Returns500()
    {
        _repo.Setup(r => r.GetAllAsync()).ThrowsAsync(SqlExceptionFactory.Create());

        var result = await CreateSut().GetAll();

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    [Fact]
    public async Task Create_WhenSqlException_Returns500()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Course>())).ThrowsAsync(SqlExceptionFactory.Create());

        var result = await CreateSut().Create(ValidRequest());

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    [Fact]
    public async Task Delete_WhenSqlException_Returns500()
    {
        _repo.Setup(r => r.DeleteAsync(It.IsAny<int>())).ThrowsAsync(SqlExceptionFactory.Create());

        var result = await CreateSut().Delete(1);

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    // ---------- Role-based access: Students read only, Teachers full CRUD ----------
    [Theory]
    [InlineData(nameof(CoursesController.Create))]
    [InlineData(nameof(CoursesController.Update))]
    [InlineData(nameof(CoursesController.Delete))]
    public void WriteActions_AreRestrictedToTeacherRole(string actionName)
    {
        var attribute = typeof(CoursesController).GetMethod(actionName)!
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .Single();

        Assert.Equal("Teacher", attribute.Roles);
    }

    [Theory]
    [InlineData(nameof(CoursesController.GetAll))]
    [InlineData(nameof(CoursesController.GetById))]
    public void ReadActions_AreOpenToAnyAuthenticatedUser(string actionName)
    {
        var methodAttributes = typeof(CoursesController).GetMethod(actionName)!
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true);
        Assert.Empty(methodAttributes); // no extra role restriction on reads

        var classAttribute = Assert.Single(
            typeof(CoursesController).GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
                .Cast<AuthorizeAttribute>());
        Assert.Null(classAttribute.Roles); // any logged-in user (Student or Teacher)
    }
}
