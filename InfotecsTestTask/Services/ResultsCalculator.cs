using InfotecsTestTask.Models;

namespace InfotecsTestTask.Services;

public class ResultsCalculator : IResultsCalculator
{
    public Result CalculateResults(List<Value> values)
    {
        DateTimeOffset minDate = values.Min(v => v.Date);
        DateTimeOffset maxDate = values.Max(v => v.Date);
        var timeSpanDelta = maxDate - minDate;
        int delta = Convert.ToInt32(timeSpanDelta.TotalSeconds);
        int averageExecutionTime = Convert.ToInt32(values.Average(v => v.ExecutionTime));
        float averageValue = values.Average(v => v.FinalValue);
        float medianValue  = values.OrderBy(v => v.FinalValue).Skip(values.Count/2).First().FinalValue;
        float minValue = values.Min(v => v.FinalValue);
        float maxValue = values.Max(v => v.FinalValue);

        return new Result
        {
            Delta = delta,
            FirstOperationDate = minDate,
            AverageExecutionTime = averageExecutionTime,
            AverageValue = averageValue,
            MedianValue = medianValue,
            MinValue = minValue,
            MaxValue = maxValue,
        };
    }
}