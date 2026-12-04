using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentPortal.Api.Data;
using StudentPortal.Api.Models;

namespace StudentPortal.Api.Controllers;

/// <summary>
/// Read: any authenticated user (Student or Teacher).
/// Create / Update / Delete: Teacher only.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repository;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(ICourseRepository repository, ILogger<CoursesController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>Lists all courses.</summary>
    /// <remarks>Allowed for any logged-in user (Student or Teacher).</remarks>
    /// <response code="200">The list of courses.</response>
    /// <response code="500">A database error occurred.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Course>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await _repository.GetAllAsync());
        }
        catch (SqlException ex) { return DbError(ex, "reading courses"); }
    }

    /// <summary>Gets one course by id.</summary>
    /// <remarks>Allowed for any logged-in user (Student or Teacher).</remarks>
    /// <param name="id">Course id (must be greater than 0).</param>
    /// <response code="200">The course.</response>
    /// <response code="400">The id is not a positive number.</response>
    /// <response code="404">No course with that id.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Course), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be a positive number." });

        try
        {
            var course = await _repository.GetByIdAsync(id);
            return course is null ? NotFound(new { message = $"Course {id} was not found." }) : Ok(course);
        }
        catch (SqlException ex) { return DbError(ex, "reading a course"); }
    }

    /// <summary>Creates a course.</summary>
    /// <remarks>Teacher only. A Student receives 403 Forbidden.</remarks>
    /// <response code="201">The created course.</response>
    /// <response code="400">Title is missing or the data is invalid.</response>
    [HttpPost]
    [Authorize(Roles = Designations.Teacher)]
    [ProducesResponseType(typeof(Course), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CourseRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { message = "Title is required." });

        try
        {
            var course = new Course
            {
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                Credits = request.Credits
            };
            course.Id = await _repository.CreateAsync(course);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }
        catch (SqlException ex) { return DbError(ex, "creating a course"); }
    }

    /// <summary>Updates a course.</summary>
    /// <remarks>Teacher only. A Student receives 403 Forbidden.</remarks>
    /// <param name="id">Id of the course to update.</param>
    /// <response code="204">Updated.</response>
    /// <response code="400">Invalid id or data.</response>
    /// <response code="404">No course with that id.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Designations.Teacher)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(int id, [FromBody] CourseRequest request)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be a positive number." });
        if (request is null || string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { message = "Title is required." });

        try
        {
            var updated = await _repository.UpdateAsync(new Course
            {
                Id = id,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                Credits = request.Credits
            });
            return updated ? NoContent() : NotFound(new { message = $"Course {id} was not found." });
        }
        catch (SqlException ex) { return DbError(ex, "updating a course"); }
    }

    /// <summary>Deletes a course.</summary>
    /// <remarks>Teacher only. A Student receives 403 Forbidden.</remarks>
    /// <param name="id">Id of the course to delete.</param>
    /// <response code="204">Deleted.</response>
    /// <response code="404">No course with that id.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Designations.Teacher)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be a positive number." });

        try
        {
            var deleted = await _repository.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { message = $"Course {id} was not found." });
        }
        catch (SqlException ex) { return DbError(ex, "deleting a course"); }
    }

    private ObjectResult DbError(SqlException ex, string action)
    {
        _logger.LogError(ex, "Database error while {Action}", action);
        return StatusCode(StatusCodes.Status500InternalServerError, new { message = "A database error occurred." });
    }
}
