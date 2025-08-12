using System.Text.Json.Serialization;

namespace TimescaleApp.Models;

public class ValueRecord
{
    public int Id { get; set; }
    public int ResultId { get; set; }
    public DateTime Date { get; set; } 
    public double ExecutionTime { get; set; }
    public double Value { get; set; }

    [JsonIgnore]
    public Result Result { get; set; }
}
