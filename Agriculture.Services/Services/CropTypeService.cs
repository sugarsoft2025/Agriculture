using AutoMapper;
using Agriculture.Common;
using Agriculture.Dtos;
using Agriculture.Repositories.Interfaces;
using Agriculture.Repositories.Models;
using Agriculture.Services.Interfaces;

namespace Agriculture.Services.Services;

public class CropTypeService : ICropTypeService
{
    private readonly ICropTypeRepository _repository;
    private readonly IMapper _mapper;

    public CropTypeService(ICropTypeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedModel<CropTypeDto>> GetAllAsync(string? search, SortOrder sortOrder,
        int page, int limit)
    {
        var count = await _repository.GetAllCountAsync(search);
        if (count == 0)
        {
            return new PagedModel<CropTypeDto>();
        }

        var data = await _repository.GetAllAsync(search,
            EnumHelper<SortOrder>.GetDisplayValue(sortOrder), page, limit);
        var items = _mapper.Map<List<CropTypeDto>>(data);

        return new PagedModel<CropTypeDto> { Items = items, TotalItems = count, CurrentPage = page };
    }

    public async Task<IEnumerable<CropTypeDto>> GetActiveAsync()
    {
        var entities = await _repository.GetActiveAsync();
        return _mapper.Map<IEnumerable<CropTypeDto>>(entities);
    }

    public async Task<CropTypeDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<CropTypeDto>(entity);
    }

    public async Task<CropTypeDto> CreateAsync(CropTypeDto model)
    {
        var existing = await _repository.FindAsync(c =>
            c.Name == model.Name && !c.IsDeleted);

        if (existing.Any())
        {
            throw new InvalidOperationException("Name already exists");
        }

        var entity = _mapper.Map<CropType>(model);
        entity.CreatedAt = DateTime.UtcNow;

        var created = await _repository.AddAsync(entity);
        return _mapper.Map<CropTypeDto>(created);
    }

    public async Task<CropTypeDto?> UpdateAsync(int id, CropTypeDto model)
    {
        var existingEntity = await _repository.GetByIdAsync(id);
        if (existingEntity == null)
            return null;

        var duplicates = await _repository.FindAsync(c =>
            c.Name == model.Name &&
            c.Id != id &&
            !c.IsDeleted);

        if (duplicates.Any())
        {
            throw new InvalidOperationException("Name already exists");
        }

        existingEntity.Name = model.Name;
        existingEntity.Description = model.Description;
        existingEntity.UpdatedBy = model.UpdatedBy;
        existingEntity.UpdatedAt = DateTime.UtcNow;
        existingEntity.IsDeleted = model.IsDeleted;

        var updated = await _repository.UpdateAsync(existingEntity);
        return _mapper.Map<CropTypeDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id, int deletedBy)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return false;

        entity.IsDeleted = true;
        entity.UpdatedBy = deletedBy;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity);
        return true;
    }
}
