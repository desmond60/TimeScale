using Microsoft.AspNetCore.Http;
using System.Text;
using TimescaleApp.Middlewares;
using TimescaleApp.Services;
using TimescaleApp.Validators;

namespace Tests;

public class CsvServiceTests
{
    private IFormFile CreateFile(string content)
    {
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        return new FormFile(stream, 0, stream.Length, "file", "test.csv");
    }

    [Fact]
    public async Task ParseCsv_Throw_FileIsEmpty()
    {
        var service = new CsvService(null, null);
        var file = CreateFile("");

        await Assert.ThrowsAsync<AppException>(() => service.ProcessCsvAsync(file));
    }

    [Fact]
    public async Task ParseCsv_Throw_WrongColumns()
    {
        var service = new CsvService(null, null);
        var file = CreateFile("Date;ExecutionTime;Value\r\n2025-08-09T15:25:00.0000Z;15.0");

        await Assert.ThrowsAsync<AppException>(() => service.ProcessCsvAsync(file));
    }

    [Fact]
    public async Task ParseCsv_Throw_WrongDate()
    {
        var service = new CsvService(null, null);
        var file = CreateFile("Date;ExecutionTime;Value\r\n20asd25-08-09T15:25:00.0000Z;5;15.0");

        await Assert.ThrowsAsync<AppException>(() => service.ProcessCsvAsync(file));
    }

    [Fact]
    public async Task ParseCsv_Throw_WrongExecutionTime()
    {
        var service = new CsvService(null, null);
        var file = CreateFile("Date;ExecutionTime;Value\r\n2025-08-09T15:25:00.0000Z;?5;15.0");

        await Assert.ThrowsAsync<AppException>(() => service.ProcessCsvAsync(file));
    }

    [Fact]
    public async Task ParseCsv_Throw_WrongValue()
    {
        var service = new CsvService(null, null);
        var file = CreateFile("Date;ExecutionTime;Value\r\n2025-08-09T15:25:00.0000Z;5;asd");

        
    }

    [Fact]
    public async Task ValidateData_Throw_CountRows()
    {
        var service = new CsvService(null, null);

        var file = CreateFile("Date;ExecutionTime;Value");

        await Assert.ThrowsAsync<AppException>(() => service.ProcessCsvAsync(file));
    }

    [Fact]
    public async Task ValidateData_IsValid_WrongDate()
    {
        var validator = new CsvValidator();
        var service = new CsvService(null, validator);

        var file = CreateFile("Date;ExecutionTime;Value\r\n1999-08-09T15:25:00.0000Z;5;10");
        var result = await service.ProcessCsvAsync(file);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task ValidateData_IsValid_WrongExecutionTime()
    {
        var validator = new CsvValidator();
        var service = new CsvService(null, validator);

        var file = CreateFile("Date;ExecutionTime;Value\r\n2025-08-09T15:25:00.0000Z;-5;10");
        var result = await service.ProcessCsvAsync(file);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task ValidateData_IsValid_WrongValue()
    {
        var validator = new CsvValidator();
        var service = new CsvService(null, validator);

        var file = CreateFile("Date;ExecutionTime;Value\r\n2025-08-09T15:25:00.0000Z;5;-10");
        var result = await service.ProcessCsvAsync(file);

        Assert.False(result.IsValid);
    }
}