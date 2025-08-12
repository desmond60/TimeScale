using TimescaleApp.DTO;

namespace TimescaleApp.Validators;

public interface ICsvValidator
{
    public ValidationResult Validate(List<ValueRecordDto> records);
}

public class CsvValidator : ICsvValidator
{
    public ValidationResult Validate(List<ValueRecordDto> records)
    {
        List<string> errors = new List<string>();

        if (records.Count < 1 || records.Count > 10000)
            errors.Add($"Количество строк должно быть от 1 до 10000. Файл имеет {records.Count} строк");

        foreach (var (record, index) in records.Select((r, i) => (r, i + 2)))
        {
            if (!record.IsDateParsed)
                errors.Add($"Дата начала не указана. Строка {index}. Формат даты: yyyy-MM-ddTHH:mm:ss.ffffZ");

            if (!record.IsExecTimeParsed)
                errors.Add($"Время выполнения не указано. Строка {index}");

            if (!record.IsValueParsed)
                errors.Add($"Значение показателя не указано. Строка {index}");


            if (record.Date < new DateTime(2000, 1, 1) || record.Date > DateTime.Now)
                errors.Add($"Дата не должна быть раньше 01.01.2000 и позже текущей. Строка {index}");


            if (record.ExecutionTime < 0)
                errors.Add($"Время выполнения не может быть меньше 0. Строка {index}");

            if (record.Value < 0)
                errors.Add($"Значение показателя не может быть меньше 0. Строка {index}");

        }

        return new ValidationResult {
                    Message = !errors.Any() ? $"Файл прошёл проверку" : $"Файл не прошёл проверку",
                    IsValid = !errors.Any(),
                    Errors = errors,
                    AddedCount = records.Count
                };
    }
}
