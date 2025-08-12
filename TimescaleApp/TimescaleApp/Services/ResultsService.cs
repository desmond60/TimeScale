using Microsoft.EntityFrameworkCore;
using TimescaleApp.Data;
using TimescaleApp.DTO;
using TimescaleApp.Models;

namespace TimescaleApp.Services;

public interface IResultsService
{
    public Task<List<Result>> GetFilteredResultsAsync(ResultsFilter filter);
    public Task<List<ValueRecord>> GetValuesLast10ByFileNameAsync(string filename);
    public Task<List<Result>> GetResult();
}

public class ResultsService : IResultsService
{
    private readonly AppDbContext _context;

    public ResultsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Result>> GetFilteredResultsAsync(ResultsFilter filter)
    {
        var query = _context.Results.Include(r => r.Values).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.FileName))
            query = query.Where(r => r.FileName == filter.FileName);

        if (filter.StartDate.HasValue)
        {
            var startUtc = DateTime.SpecifyKind(filter.StartDate.Value, DateTimeKind.Utc);
            query = query.Where(r => r.MinDate >= startUtc);
        }

        if (filter.EndDate.HasValue)
        {
            var endUtc = DateTime.SpecifyKind(filter.EndDate.Value, DateTimeKind.Utc);
            query = query.Where(r => r.MinDate <= endUtc);
        }

        if (filter.AvgValueMin.HasValue)
            query = query.Where(r => r.AvgValue >= filter.AvgValueMin);

        if (filter.AvgValueMax.HasValue)
            query = query.Where(r => r.AvgValue <= filter.AvgValueMax);

        if (filter.AvgExecutionTimeMin.HasValue)
            query = query.Where(r => r.AvgExecutionTime >= filter.AvgExecutionTimeMin);

        if (filter.AvgExecutionTimeMax.HasValue)
            query = query.Where(r => r.AvgExecutionTime <= filter.AvgExecutionTimeMax);

        var result = await query.ToListAsync();
        return result;
    }

    public async Task<List<ValueRecord>> GetValuesLast10ByFileNameAsync(string filename)
    {
        var query = _context.Values.AsQueryable();

        var values = await query.Where(v => v.Result.FileName == filename).OrderByDescending(v => v.Date).Take(10).ToListAsync();
        return values;
    }

    public async Task<List<Result>> GetResult()
    {
        return await _context.Results.Include(r => r.Values).Take(10).ToListAsync();
    }
}
