using Microsoft.AspNetCore.Mvc;
using TimescaleApp.Middlewares;
using TimescaleApp.Services;

namespace TimescaleApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CsvController : ControllerBase
{
    private readonly ICsvService _csvService;

    public CsvController(ICsvService csvService)
    {
        _csvService = csvService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadCSV(IFormFile? file)
    {
        if (file is null)
            throw new AppException($"Файл не загружен");//return BadRequest(new { message = $"Файл не загружен" });

        var result = await _csvService.ProcessCsvAsync(file);

        if (!result.IsValid)
            throw new AppException($"Неккоректный CSV:\n {result}");

        return Ok(result);
    }
}
