using HLLLaba4.Data;
using HLLLaba4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HLLLaba4.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GradeDetailsResponse>>> GetGrades()
    {
        return Ok(await CreateGradeDetailsQuery().ToListAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GradeDetailsResponse>> GetGrade(Guid id)
    {
        var grade = await CreateGradeDetailsQuery().FirstOrDefaultAsync(item => item.Id == id);
        return grade is null ? NotFound() : Ok(grade);
    }

    [HttpPost]
    public async Task<ActionResult<Grade>> CreateGrade(GradeCreateRequest request)
    {
        if (!await GradeRelationsAreValid(request.EnrollmentId, request.AssignmentId))
        {
            return BadRequest("Enrollment and assignment must exist and belong to the same course.");
        }

        var grade = new Grade
        {
            EnrollmentId = request.EnrollmentId,
            AssignmentId = request.AssignmentId,
            Value = request.Value
        };

        context.Grades.Add(grade);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetGrade), new { id = grade.Id }, grade);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateGrade(Guid id, GradeUpdateRequest request)
    {
        if (!await GradeRelationsAreValid(request.EnrollmentId, request.AssignmentId))
        {
            return BadRequest("Enrollment and assignment must exist and belong to the same course.");
        }

        var grade = await context.Grades.FirstOrDefaultAsync(item => item.Id == id);
        if (grade is null)
        {
            return NotFound();
        }

        grade.EnrollmentId = request.EnrollmentId;
        grade.AssignmentId = request.AssignmentId;
        grade.Value = request.Value;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteGrade(Guid id)
    {
        var grade = await context.Grades.FirstOrDefaultAsync(item => item.Id == id);
        if (grade is null)
        {
            return NotFound();
        }

        context.Grades.Remove(grade);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> GradeRelationsAreValid(Guid enrollmentId, Guid assignmentId)
    {
        var enrollment = await context.Enrollments.AsNoTracking().FirstOrDefaultAsync(item => item.Id == enrollmentId);
        var assignment = await context.Assignments.AsNoTracking().FirstOrDefaultAsync(item => item.Id == assignmentId);

        return enrollment is not null
            && assignment is not null
            && enrollment.CourseId == assignment.CourseId;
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
