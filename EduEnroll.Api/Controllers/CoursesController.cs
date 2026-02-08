using EduEnroll.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduEnroll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]  
public class CoursesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(IMediator mediator, ILogger<CoursesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }


    [HttpGet]
    public async Task<IActionResult> GetCourses()
    {
        _logger.LogInformation("Someone is requesting the list of courses");

        var query = new GetCoursesQuery();
        var courses = await _mediator.Send(query);

        _logger.LogInformation("Returning {Count} courses", courses.Count());

        return Ok(courses);
    }
}
