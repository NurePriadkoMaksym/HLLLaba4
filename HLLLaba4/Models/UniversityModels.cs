using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace HLLLaba4.Models;

[Table("Students")]
public class Student
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Range(16, 100)]
    public int Age { get; set; }
}

[Table("Teachers")]
public class Teacher
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Department { get; set; } = string.Empty;
}

[Table("Courses")]
public class Course
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public Guid TeacherId { get; set; }
}

[Table("Enrollments")]
public class Enrollment
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime EnrolledAt { get; set; }
}

[Table("Assignments")]
public class Assignment
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    public DateTime DueDate { get; set; }
}

[Table("Grades")]
public class Grade
{
    public Guid Id { get; set; }
    public Guid EnrollmentId { get; set; }
    public Guid AssignmentId { get; set; }

    [Column("Grade")]
    [JsonPropertyName("grade")]
    [Range(0, 100)]
    public decimal Value { get; set; }
}

public record StudentCreateRequest(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress, StringLength(150)] string Email,
    [Range(16, 100)] int Age);

public record StudentUpdateRequest(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress, StringLength(150)] string Email,
    [Range(16, 100)] int Age);

public record CourseCreateRequest(
    [Required, StringLength(120)] string Title,
    [StringLength(500)] string? Description,
    Guid TeacherId);

public record CourseUpdateRequest(
    [Required, StringLength(120)] string Title,
    [StringLength(500)] string? Description,
    Guid TeacherId);

public record GradeCreateRequest(
    Guid EnrollmentId,
    Guid AssignmentId,
    [property: JsonPropertyName("grade"), Range(0, 100)] decimal Value);

public record GradeUpdateRequest(
    Guid EnrollmentId,
    Guid AssignmentId,
    [property: JsonPropertyName("grade"), Range(0, 100)] decimal Value);

public record GradeDetailsResponse(
    Guid Id,
    Guid EnrollmentId,
    Guid StudentId,
    string StudentName,
    Guid CourseId,
    string CourseTitle,
    Guid AssignmentId,
    string AssignmentTitle,
    [property: JsonPropertyName("grade")] decimal Value);
