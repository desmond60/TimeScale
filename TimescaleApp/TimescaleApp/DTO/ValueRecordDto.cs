namespace TimescaleApp.DTO;

public class ValueRecordDto
{
    public DateTime Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }

    public bool IsDateParsed { get; set; }
    public bool IsExecTimeParsed { get; set; }
    public bool IsValueParsed { get; set; }
}
