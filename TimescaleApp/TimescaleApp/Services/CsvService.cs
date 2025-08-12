using Microsoft.EntityFrameworkCore;
using System.Globalization;
using TimescaleApp.Data;
using TimescaleApp.DTO;
using TimescaleApp.Middlewares;
using TimescaleApp.Models;
using TimescaleApp.Validators;

namespace TimescaleApp.Services;

public interface ICsvService
{
    Task<ValidationResult> ProcessCsvAsync(IFormFile file);
}

public class CsvService : ICsvService
{
    private readonly AppDbContext _context;
    private readonly ICsvValidator _validator;

    public CsvService(AppDbContext context, ICsvValidator validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ValidationResult> ProcessCsvAsync(IFormFile file)
    {
        List<ValueRecordDto> records = await ParseCsvAsync(file);

        if (!records.Any())
            throw new AppException($"Файл не содержит корректных данных");

        var validationResult = _validator.Validate(records);
        if (!validationResult.IsValid)
            return validationResult;

        await SaveDataAsync(Path.GetFileNameWithoutExtension(file.FileName), records);

        return validationResult;
    }

    private async Task<List<ValueRecordDto>> ParseCsvAsync(IFormFile file)
    {
        using var reader = new StreamReader(file.OpenReadStream());
        var lines = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(lines))
            throw new AppException($"Файл пустой");

        var rows = lines.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var records = new List<ValueRecordDto>();
        foreach (var row in rows.Skip(1))
        {
            var cols = row.Split(';', StringSplitOptions.TrimEntries);

            if (cols.Length < 3)
                throw new AppException($"Неправильная строчка в CSV - {row}");

            bool dateParsed = DateTime.TryParseExact(cols[0], "yyyy-MM-dd'T'HH:mm:ss.ffff'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime date);
            if (!dateParsed)
                throw new AppException($"Неверный формат даты в CSV '{cols[0]}'. Формат: yyyy-MM-ddTHH:mm:ss.ffffZ");
            date = DateTime.SpecifyKind(date, DateTimeKind.Utc);

            bool executionTimeParsed = double.TryParse(cols[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double executionTime);
            if (!executionTimeParsed)
                throw new AppException($"Неверное число времени выполнения в CSV '{cols[1]}'");

            bool valueParsed = double.TryParse(cols[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double value);
            if (!valueParsed)
                throw new AppException($"Неверное значение в CSV '{cols[2]}'");

            ValueRecordDto record = new ValueRecordDto()
            {
                Date = date,
                ExecutionTime = executionTime,
                Value = value,

                IsDateParsed = dateParsed,
                IsExecTimeParsed = executionTimeParsed,
                IsValueParsed = valueParsed
            };

            records.Add(record);
        }

        return records;
    }

    private async Task SaveDataAsync(string filename, List<ValueRecordDto> records)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var oldRecords = await _context.Results.FirstOrDefaultAsync(r => r.FileName == filename);
        if (oldRecords is not null)
            _context.Results.Remove(oldRecords);

        var values = records.Select(r => r.Value).OrderBy(x => x).ToList();

        if (!values.Any())
            throw new AppException($"Нет данных для подсчета интегральных результатов");

        int mid = values.Count / 2;
        double median = (values.Count % 2 != 0 ? values[mid] : (values[mid - 1] + values[mid]) / 2.0);

        Result result = new Result
        {
            FileName = filename,
            DeltaTime = (records.Max(r => r.Date) - records.Min(r => r.Date)).TotalSeconds,
            MinDate = records.Min(r => r.Date),
            AvgExecutionTime = records.Average(r => r.ExecutionTime),
            AvgValue = records.Average(r => r.Value),
            MedianValue = median,
            MaxValue = records.Max(r => r.Value),
            MinValue = records.Min(r => r.Value),

            Values = records.Select(x => new ValueRecord() { Date = x.Date, ExecutionTime = x.ExecutionTime, Value = x.Value }).ToList()
        };

        _context.Results.Add(result);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();
    }
}
