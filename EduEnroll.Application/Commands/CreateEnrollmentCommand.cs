using EduEnroll.Application.DTOs;
using EduEnroll.Domain.Entities;
using EduEnroll.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EduEnroll.Application.Commands;

public record CreateEnrollmentCommand(int StudentId, int CourseId) : IRequest<EnrollmentResult>;

public class EnrollmentResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public CreateEnrollmentResponse? Data { get; set; }

    public static EnrollmentResult Ok(CreateEnrollmentResponse data) => new() { Success = true, Data = data };
    public static EnrollmentResult Fail(string message) => new() { Success = false, ErrorMessage = message };
}

public class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, EnrollmentResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<CreateEnrollmentCommandHandler> _logger;

    public CreateEnrollmentCommandHandler(
        IUnitOfWork unitOfWork,
        IUserRepository userRepository,
        ILogger<CreateEnrollmentCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<EnrollmentResult> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting enrollment...");

        var student = await _userRepository.GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null) return EnrollmentResult.Fail("Student not found.");

        try
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(request.CourseId, cancellationToken);
            if (course == null) return EnrollmentResult.Fail("Course not found.");

            bool alreadyEnrolled = await _unitOfWork.Enrollments.ExistsAsync(request.StudentId, request.CourseId, cancellationToken);
            if (alreadyEnrolled) return EnrollmentResult.Fail("Already enrolled.");

            if (course.CurrentEnrollmentCount >= course.MaxCapacity)
            {
                return EnrollmentResult.Fail("Course is full.");
            }

            bool hasConflict = await _unitOfWork.Enrollments.HasScheduleConflict(request.StudentId, course.StartDate, course.EndDate, cancellationToken);
            if (hasConflict) return EnrollmentResult.Fail("Schedule conflict.");

            var newEnrollment = new Enrollment 
            { 
                StudentId = request.StudentId, 
                CourseId = request.CourseId, 
                DateEnrolled = DateTime.UtcNow 
            };

            course.CurrentEnrollmentCount++;
            
            await _unitOfWork.Enrollments.CreateAsync(newEnrollment, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return EnrollmentResult.Ok(new CreateEnrollmentResponse(
                Id: newEnrollment.Id,
                StudentId: newEnrollment.StudentId,
                CourseId: newEnrollment.CourseId,
                CourseTitle: course.Title,
                DateEnrolled: newEnrollment.DateEnrolled
            ));
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Concurrency conflict for CourseId {CourseId}", request.CourseId);
            return EnrollmentResult.Fail("The course seat was taken by another student just now. Please try again.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create enrollment");
            return EnrollmentResult.Fail("Unable to complete enrollment.");
        }
    }
}
