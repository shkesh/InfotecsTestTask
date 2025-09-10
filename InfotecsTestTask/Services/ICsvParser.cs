using Value = InfotecsTestTask.Models.Value;

namespace InfotecsTestTask.Services;

public interface ICsvParser
{
    public Task<List<Value>> ConvertCsvToValues(IFormFile file);
}