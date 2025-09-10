using InfotecsTestTask.Database;
using Microsoft.AspNetCore.Mvc;
using InfotecsTestTask.Services;

namespace InfotecsTestTask.Controllers;

[ApiController]
[Route("API/[controller]")]
public class CsvUploadingController : ControllerBase
{
    private readonly ILogger<CsvUploadingController> _logger;
    private readonly ICsvParser _parser;
    private readonly IResultsCalculator _calculator;
    private readonly DatabaseContext _context;
    
    public CsvUploadingController(
        ILogger<CsvUploadingController> logger,
        ICsvParser parser,
        IResultsCalculator calculator,
        DatabaseContext context)
    {
        _logger = logger;
        _parser = parser;
        _calculator = calculator;
        _context = context;
    }
    
    [HttpPost("uploadFile")]
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        try
        {
            string fileName = file.FileName;
            var values = await _parser.ConvertCsvToValues(file);
            var result = _calculator.CalculateResults(values);
            result.FileName = fileName;
            await using (_context)
            {
                await _context.Values.AddRangeAsync(values);
                var repeatedResults = _context.Results.FirstOrDefault(r => r.FileName == fileName);
                if (repeatedResults != null)
                    _context.Results.Remove(repeatedResults);
                await _context.Results.AddRangeAsync(result);
                await _context.SaveChangesAsync();
            }
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return BadRequest("Error: " +  ex.Message);
        }
    }
}