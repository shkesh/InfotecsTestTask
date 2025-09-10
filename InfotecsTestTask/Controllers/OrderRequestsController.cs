using InfotecsTestTask.Database;
using InfotecsTestTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace InfotecsTestTask.Controllers;

[ApiController]
[Route("API/[controller]")]
public class OrderRequests : ControllerBase
{
    private readonly DatabaseContext _context;

    public OrderRequests(DatabaseContext context)
    {
        _context = context;
    }
    
    [HttpGet("lastByFilename/{fileName}")]
    public IActionResult GetLastByFileName(string fileName)
    {
        var results = _context.Results
            .Where(r => r.FileName == fileName)
            .OrderByDescending(r => r.FirstOperationDate)
            .Take(10)
            .ToList();
        return Ok(results);
    }
}
