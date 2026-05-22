using HLLLaba4.Data;
using HLLLaba4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HLLLaba4.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
    {
        return Ok(await context.Students.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Student>> GetStudent(Guid id)
    {
        var student = await context.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpGet("{id:guid}/grades")]
    public async Task<ActionResult<IEnumerable<GradeDetailsResponse>>> GetStudentGrades(Guid id)
    {
        if (!await context.Students.AnyAsync(item => item.Id == id))
        {
            return NotFound();
        }

        var grades = await CreateGradeDetailsQuery()
            .Where(item => item.StudentId == id)
            .ToListAsync();

        return Ok(grades);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> CreateStudent(StudentCreateRequest request)
    {
        var student = new Student
        {
            Name = request.Name,
            Email = request.Email,
            Age = request.Age
        };

        context.Students.Add(student);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateStudent(Guid id, StudentUpdateRequest request)
    {
        var student = await context.Students.FirstOrDefaultAsync(item => item.Id == id);
        if (student is null)
        {
            return NotFound();
        }

        student.Name = request.Name;
        student.Email = request.Email;
        student.Age = request.Age;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteStudent(Guid id)
    {
        var student = await context.Students.FirstOrDefaultAsync(item => item.Id == id);
        if (student is null)
        {
            return NotFound();
        }

        var enrollmentIds = await context.Enrollments
            .Where(item => item.StudentId == id)
            .Select(item => item.Id)
            .ToListAsync();

        await context.Grades
            .Where(item => enrollmentIds.Contains(item.EnrollmentId))
            .ExecuteDeleteAsync();

        await context.Enrollments
            .Where(item => item.StudentId == id)
            .ExecuteDeleteAsync();

        context.Students.Remove(student);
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
