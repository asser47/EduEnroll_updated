namespace EduEnroll.Application.DTOs;

public record EnrollmentDto(
    int Id,
    int StudentId,
    string StudentName,
    int CourseId,
    string CourseTitle,
    DateTime DateEnrolled
);
