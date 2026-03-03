using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Agriculture.Repositories.Data;
using Agriculture.Repositories.Interfaces;
using Agriculture.Repositories.Models;

namespace Agriculture.Repositories.Repositories;

public class CropTypeRepository : ICropTypeRepository
{
    private readonly AgricultureDbContext _context;

    public CropTypeRepository(AgricultureDbContext context)
    {
        _context = context;
    }

    public async Task<CropType> AddAsync(CropType entity)
    {
        await _context.CropTypes.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null)
            return false;

        _context.CropTypes.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<CropType>> FindAsync(Expression<Func<CropType, bool>> predicate)
    {
        return await _context.CropTypes.Where(predicate).ToListAsync();
    }

    public async Task<IEnumerable<CropType>> GetActiveAsync()
    {
        return await _context.CropTypes
            .Exists()
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<CropType>> GetAllAsync(string? search, string sortBy,
        int pageNumber = Constants.PageNumber, int limit = Constants.DefaultPageLimit)
    {
        var query = GetFilterQuery(search);
        query = sortBy switch
        {
            Constants.Desc => query.OrderByDescending(c => c.Name),
            _ => query.OrderBy(c => c.Name)
        };

        query = query.Skip((pageNumber - 1) * limit).Take(limit);
        return await query.ToListAsync();
    }

    public async Task<int> GetAllCountAsync(string? search)
    {
        var query = GetFilterQuery(search);
        return await query.CountAsync();
    }

    public async Task<CropType?> GetByIdAsync(int id)
    {
        return await _context.CropTypes
            .Exists()
            .AsNoTracking()
            .Where(c => c.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<CropType> UpdateAsync(CropType entity)
    {
        _context.CropTypes.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    private IQueryable<CropType> GetFilterQuery(string? search)
    {
        var query = _context.CropTypes.Exists().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Name.ToLower().Contains(search.ToLower()));
        }
        return query;
    }
}
