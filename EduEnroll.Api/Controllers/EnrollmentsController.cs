using EduEnroll.Application.Commands;
using EduEnroll.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduEnroll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]  
[Authorize]  
public class EnrollmentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<EnrollmentsController> _logger;

    public EnrollmentsController(IMediator mediator, ILogger<EnrollmentsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

  
    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentRequest request, CancellationToken ct)
    {
        var studentIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(studentIdFromToken) || !int.TryParse(studentIdFromToken, out var studentId))
        {
            _logger.LogWarning("Could not get student ID from JWT token");
            return Unauthorized(new { message = "Invalid token. Please login again." });
        }

        _logger.LogInformation("Student {StudentId} wants to enroll in Course {CourseId}",
            studentId, request.CourseId);

        var command = new CreateEnrollmentCommand(studentId, request.CourseId);
        var result = await _mediator.Send(command, ct);

        if (!result.Success)
        {
            _logger.LogWarning("Enrollment failed: {Error}", result.ErrorMessage);
            return BadRequest(new { message = result.ErrorMessage });
        }

        _logger.LogInformation("Enrollment successful! ID: {EnrollmentId}", result.Data!.Id);

        return CreatedAtAction(nameof(CreateEnrollment), new { id = result.Data.Id }, result.Data);
    }
}
