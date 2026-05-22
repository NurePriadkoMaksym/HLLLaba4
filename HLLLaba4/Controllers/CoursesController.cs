using HLLLaba4.Data;
using HLLLaba4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HLLLaba4.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
    {
        return Ok(await context.Courses.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Course>> GetCourse(Guid id)
    {
        var course = await context.Courses.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpGet("{id:guid}/students")]
    public async Task<ActionResult<IEnumerable<Student>>> GetCourseStudents(Guid id)
    {
        if (!await context.Courses.AnyAsync(item => item.Id == id))
        {
            return NotFound();
        }

        var students = await (
            from enrollment in context.Enrollments.AsNoTracking()
            join student in context.Students.AsNoTracking() on enrollment.StudentId equals student.Id
            where enrollment.CourseId == id
            select student)
            .ToListAsync();

        return Ok(students);
    }

    [HttpGet("{id:guid}/grades")]
    public async Task<ActionResult<IEnumerable<GradeDetailsResponse>>> GetCourseGrades(Guid id)
    {
        if (!await context.Courses.AnyAsync(item => item.Id == id))
        {
            return NotFound();
        }

        var grades = await CreateGradeDetailsQuery()
            .Where(item => item.CourseId == id)
            .ToListAsync();

        return Ok(grades);
    }

    [HttpPost]
    public async Task<ActionResult<Course>> CreateCourse(CourseCreateRequest request)
    {
        if (!await context.Teachers.AnyAsync(item => item.Id == request.TeacherId))
        {
            return BadRequest($"Teacher with id {request.TeacherId} does not exist.");
        }

        var course = new Course
        {
            Title = request.Title,
            Description = request.Description,
            TeacherId = request.TeacherId
        };

        context.Courses.Add(course);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateCourse(Guid id, CourseUpdateRequest request)
    {
        if (!await context.Teachers.AnyAsync(item => item.Id == request.TeacherId))
        {
            return BadRequest($"Teacher with id {request.TeacherId} does not exist.");
        }

        var course = await context.Courses.FirstOrDefaultAsync(item => item.Id == id);
        if (course is null)
        {
            return NotFound();
        }

        course.Title = request.Title;
        course.Description = request.Description;
        course.TeacherId = request.TeacherId;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCourse(Guid id)
    {
        var course = await context.Courses.FirstOrDefaultAsync(item => item.Id == id);
        if (course is null)
        {
            return NotFound();
        }

        var enrollmentIds = await context.Enrollments
            .Where(item => item.CourseId == id)
            .Select(item => item.Id)
            .ToListAsync();

        var assignmentIds = await context.Assignments
            .Where(item => item.CourseId == id)
            .Select(item => item.Id)
            .ToListAsync();

        await context.Grades
            .Where(item => enrollmentIds.Contains(item.EnrollmentId) || assignmentIds.Contains(item.AssignmentId))
            .ExecuteDeleteAsync();

        await context.Enrollments
            .Where(item => item.CourseId == id)
            .ExecuteDeleteAsync();

        await context.Assignments
            .Where(item => item.CourseId == id)
            .ExecuteDeleteAsync();

        context.Courses.Remove(course);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private IQueryable<GradeDetailsResponse> CreateGradeDetailsQuery()
    {
        return from grade in context.Grades.AsNoTracking()
               join enrollment in context.Enrollments.AsNoTracking() on grade.EnrollmentId equals enrollment.Id
               join student in context.Students.AsNoTracking() on enrollment.StudentId equals student.Id
               join course in context.Courses.AsNoTracking() on enrollment.CourseId equals course.Id
               join assignment in context.Assignments.AsNoTracking() on grade.AssignmentId equals assignment.Id
               select new GradeDetailsResponse(
                   grade.Id,
                   grade.EnrollmentId,
                   student.Id,
                   student.Name,
                   course.Id,
                   course.Title,
                   assignment.Id,
                   assignment.Title,
                   grade.Value);
    }
}
