namespace EduEnroll.Application.DTOs;

public record CreateEnrollmentRequest(int CourseId);

public record CreateEnrollmentResponse(
    int Id,
    int StudentId,
    int CourseId,
    string CourseTitle,
    DateTime DateEnrolled
);
