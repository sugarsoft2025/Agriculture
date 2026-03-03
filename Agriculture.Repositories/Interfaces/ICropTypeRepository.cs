using System.Linq.Expressions;
using Agriculture.Repositories.Models;

namespace Agriculture.Repositories.Interfaces;

public interface ICropTypeRepository
{
    Task<IEnumerable<CropType>> GetActiveAsync();
    Task<List<CropType>> GetAllAsync(string? search, string sortBy,
        int pageNumber = Constants.PageNumber, int limit = Constants.DefaultPageLimit);
    Task<int> GetAllCountAsync(string? search);
    Task<CropType?> GetByIdAsync(int id);
    Task<IEnumerable<CropType>> FindAsync(Expression<Func<CropType, bool>> predicate);
    Task<CropType> AddAsync(CropType entity);
    Task<CropType> UpdateAsync(CropType entity);
    Task<bool> DeleteAsync(int id);
}
