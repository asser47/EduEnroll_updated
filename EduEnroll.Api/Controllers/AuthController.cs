using EduEnroll.Application.Commands;
using EduEnroll.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")] 
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IMediator mediator, ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Login attempt for: {Email}", request.Email);

        var command = new LoginCommand(request.Email, request.Password);
        var result = await _mediator.Send(command, ct);

        if (result == null)
        {
            _logger.LogWarning("Login failed for: {Email}", request.Email);
            return Unauthorized(new { message = "Invalid email or password." });
        }

        _logger.LogInformation("Login successful for: {Email}", request.Email);
        return Ok(result);
    }
}