using InfotecsTestTask.Database;
using InfotecsTestTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace InfotecsTestTask.Controllers;

[ApiController]
[Route("API/[controller]")]
[Produces("application/json")]
public class FilterRequestsController : ControllerBase
{
    private readonly DatabaseContext _context;

    public FilterRequestsController(DatabaseContext context)
    {
        _context = context;
    }
    
    [HttpGet("byFilename/{fileName}")]
    [ProducesResponseType(typeof(List<Result>), StatusCodes.Status200OK)]
    public IActionResult ByFileName(string fileName)
    {
        var results = _context.Results
            .Where(r => r.FileName.Contains(fileName))
            .ToList();
        return Ok(results);
    }
    
    [HttpGet("byFirstOperationDate")]
    [ProducesResponseType(typeof(List<Result>), StatusCodes.Status200OK)]
    public  IActionResult ByFirstOperationDate(
        [FromQuery] DateTimeOffset startDate, 
        [FromQuery] DateTimeOffset endDate)
    {
        var results = _context.Results
            .Where(r => r.FirstOperationDate >= startDate && r.FirstOperationDate <= endDate)
            .ToList();
        return Ok(results);
    }

    [HttpGet("byAverageValue")]
    [ProducesResponseType(typeof(List<Result>), StatusCodes.Status200OK)]
    public IActionResult ByAverageValue(
        [FromQuery] float minValue, 
        [FromQuery] float maxValue)
    {
        var results = _context.Results
            .Where(r => r.AverageValue >= minValue && r.AverageValue <= maxValue)
            .ToList();
        return Ok(results);
    }

    [HttpGet("byAverageExecutionTime")]
    [ProducesResponseType(typeof(List<Result>), StatusCodes.Status200OK)]
    public IActionResult ByAverageExecutionTime(
        [FromQuery] int minSeconds, 
        [FromQuery] int maxSeconds)
    {
        var results = _context.Results
            .Where(r => r.AverageExecutionTime >= minSeconds && r.AverageExecutionTime <= maxSeconds)
            .ToList();
        return Ok(results);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Result>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var results = _context.Results.ToList();
        return Ok(results);
    }
}