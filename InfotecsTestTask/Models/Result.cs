using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfotecsTestTask.Models;

[Table("results")]
public class Result
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    [Column("filename")]
    public string FileName { get; set; }
    [Column("delta")]
    public int Delta { get; set; }
    [Column("firstoperationdate")]
    public DateTimeOffset FirstOperationDate { get; set; }
    [Column("averageexecutiontime")]
    public int AverageExecutionTime { get; set; }
    [Column("averagevalue")]
    public float AverageValue { get; set; }
    [Column("medianvalue")]
    public float MedianValue { get; set; }
    [Column("maxvalue")]
    public float MaxValue { get; set; }
    [Column("minvalue")]
    public float MinValue { get; set; }
}