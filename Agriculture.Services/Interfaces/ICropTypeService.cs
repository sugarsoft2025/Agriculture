using Agriculture.Dtos;

namespace Agriculture.Services.Interfaces;

public interface ICropTypeService
{
    Task<PagedModel<CropTypeDto>> GetAllAsync(string? search, SortOrder sortOrder, int page, int limit);
    Task<IEnumerable<CropTypeDto>> GetActiveAsync();
    Task<CropTypeDto?> GetByIdAsync(int id);
    Task<CropTypeDto> CreateAsync(CropTypeDto model);
    Task<CropTypeDto?> UpdateAsync(int id, CropTypeDto model);
    Task<bool> DeleteAsync(int id, int deletedBy);
}
