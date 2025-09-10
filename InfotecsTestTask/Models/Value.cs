using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfotecsTestTask.Models;

[Table("values")]
public class Value
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    [Column("date")]
    public DateTimeOffset Date { get; set; }
    [Column("executiontime")]
    public int ExecutionTime { get; set; }
    [Column("value")]
    public float FinalValue { get; set; }
}