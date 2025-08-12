using Microsoft.AspNetCore.Mvc;
using TimescaleApp.DTO;
using TimescaleApp.Middlewares;
using TimescaleApp.Models;
using TimescaleApp.Services;

namespace TimescaleApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResultsController : ControllerBase
{
    private readonly IResultsService _resultsService;

    public ResultsController(IResultsService resultsService)
    {
        _resultsService = resultsService;
    }

    [HttpGet("filter")]
    public async Task<ActionResult<IEnumerable<Result>>> Get([FromQuery] ResultsFilter filter)
    {
        var result = await _resultsService.GetFilteredResultsAsync(filter);
        if (!result.Any()) return Ok(new { message = $"Нет данных" });
        return Ok(result);
    }

    [HttpGet("last10")]
    public async Task<ActionResult<IEnumerable<ValueRecord>>> GetLast10ByFileName([FromQuery] string? filename)
    {
        if (string.IsNullOrWhiteSpace(filename))
            throw new AppException($"Имя файла обязательно");

        var result = await _resultsService.GetValuesLast10ByFileNameAsync(filename);
        if (!result.Any()) return Ok(new { message = $"Нет данных" });
        return Ok(result);
    }

    [HttpGet("allData")]
    public async Task<IActionResult> GetAllData()
    {
        var results = await _resultsService.GetResult();
        return Ok(results);
    }
}
