using Value = InfotecsTestTask.Models.Value;
using System.Globalization;

namespace InfotecsTestTask.Services;

public class CsvParser : ICsvParser
{
    public async Task<List<Value>> ConvertCsvToValues(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new Exception("No file uploaded");
        if (Path.GetExtension(file.FileName).ToLower() != ".csv")
            throw new Exception("File is not a CSV");

        string csvString = string.Empty;
        using (var reader = new StreamReader(file.OpenReadStream()))
        {
            csvString = await reader.ReadToEndAsync();
        }
        
        var values = new List<Value>();
        var csvLines = csvString.Split("\r\n").ToList();
        csvLines = csvLines.Skip(1).ToList();
        if (csvLines.Count < 1 || csvLines.Count > 10_000)
            throw new Exception("Invalid count of lines (less than 1 or more than 10 000)");
        foreach (var line in csvLines)
        {
            if (string.IsNullOrEmpty(line))
                continue;
            var valuesLine = line.Split(';');
            if (!DateTime.TryParseExact(valuesLine[0], "yyyy-MM-dd'T'HH-mm-ss.ffff'Z'", CultureInfo.CurrentCulture, DateTimeStyles.RoundtripKind, out DateTime date)
                || date > DateTime.Today
                || date < new DateTime(2000, 1, 1))
                throw new Exception($"CSV parser: Invalid date - {valuesLine[0]}");
            if (!int.TryParse(valuesLine[1], null, out int executionTime)
                || executionTime < 0)
                throw new Exception($"CSV parser: Invalid execution time - {valuesLine[1]}");
            if (!float.TryParse(valuesLine[2], null, out float finalValue)
                || finalValue < 0)
                throw new Exception($"CSV parser: Invalid value - {valuesLine[2]}");

            values.Add(new Value
            {
                Date = new DateTimeOffset(date,  TimeSpan.Zero),
                ExecutionTime = executionTime,
                FinalValue = finalValue
            });
        }
        return values;
    }
}