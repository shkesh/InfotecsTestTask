using InfotecsTestTask.Models;

namespace InfotecsTestTask.Services;

public interface IResultsCalculator
{
    public Result CalculateResults(List<Value> values);
}