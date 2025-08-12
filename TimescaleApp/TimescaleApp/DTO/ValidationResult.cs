namespace TimescaleApp.DTO;

public class ValidationResult
{
    public string Message { get; set; }
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; }
    public int AddedCount { get; set; }
}
