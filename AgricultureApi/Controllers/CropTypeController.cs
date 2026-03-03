using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Agriculture.Dtos;
using Agriculture.Services.Interfaces;
using AgricultureApi.Extensions;

namespace AgricultureApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
[Authorize(Roles = "Admin, AgricultureManager, AgricultureSuperviser")]
public class CropTypeController : ControllerBase
{
    private readonly ICropTypeService _cropTypeService;
    private readonly ILogger<CropTypeController> _logger;

    public CropTypeController(
        ICropTypeService cropTypeService,
        ILogger<CropTypeController> logger)
    {
        _cropTypeService = cropTypeService;
        _logger = logger;
    }

    [HttpGet("all")]
    [SwaggerOperation(Summary = "Get all crop types", Description = "Retrieves all crop types from the database")]
    [SwaggerResponse(StatusCodes.Status200OK, "Returns the list of crop types", typeof(PagedModel<CropTypeDto>))]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<ActionResult<PagedModel<CropTypeDto>>> GetAllAsync(
        [FromQuery] string? search,
        SortOrder sortBy = SortOrder.Asc,
        int page = Constants.PageNumber,
        int limit = Constants.DefaultPageLimit)
    {
        var cropTypes = await _cropTypeService.GetAllAsync(search, sortBy, page, limit);
        return Ok(cropTypes);
    }

    [HttpGet("active")]
    [SwaggerOperation(Summary = "Get active crop types", Description = "Retrieves only active crop types")]
    [SwaggerResponse(StatusCodes.Status200OK, "Returns the list of active crop types", typeof(IEnumerable<CropTypeDto>))]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<ActionResult<IEnumerable<CropTypeDto>>> GetActive()
    {
        try
        {
            var cropTypes = await _cropTypeService.GetActiveAsync();
            return Ok(cropTypes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching active crop types");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request");
        }
    }

    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get crop type by ID", Description = "Retrieves a specific crop type by its ID")]
    [SwaggerResponse(StatusCodes.Status200OK, "Returns the crop type", typeof(CropTypeDto))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Crop type not found")]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<ActionResult<CropTypeDto>> GetById(int id)
    {
        try
        {
            var cropType = await _cropTypeService.GetByIdAsync(id);
            if (cropType == null)
                return NotFound($"Crop type with ID {id} not found");

            return Ok(cropType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching crop type with ID {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request");
        }
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create a new crop type", Description = "Creates a new crop type. CreatedBy is extracted from JWT token.")]
    [SwaggerResponse(StatusCodes.Status201Created, "Crop type created successfully", typeof(CropTypeDto))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid request data")]
    [SwaggerResponse(StatusCodes.Status401Unauthorized, "User not authenticated")]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<ActionResult<CropTypeDto>> Create([FromBody] CropTypeCreateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            if (userId == null)
            {
                _logger.LogWarning("No user ID found in JWT token, using default value 1");
                userId = 1;
            }

            var model = new CropTypeDto
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedBy = userId.Value,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _cropTypeService.CreateAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating crop type");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request");
        }
    }

    [HttpPut("{id}")]
    [SwaggerOperation(Summary = "Update a crop type", Description = "Updates an existing crop type. UpdatedBy is extracted from JWT token.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Crop type updated successfully", typeof(CropTypeDto))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid request data")]
    [SwaggerResponse(StatusCodes.Status401Unauthorized, "User not authenticated")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Crop type not found")]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<ActionResult<CropTypeDto>> Update(int id, [FromBody] CropTypeUpdateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            if (userId == null)
            {
                _logger.LogWarning("No user ID found in JWT token, using default value 1");
                userId = 1;
            }

            var model = new CropTypeDto
            {
                Name = dto.Name,
                Description = dto.Description,
                UpdatedBy = userId.Value,
                IsDeleted = dto.IsDeleted
            };

            var updated = await _cropTypeService.UpdateAsync(id, model);
            if (updated == null)
                return NotFound($"Crop type with ID {id} not found");

            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating crop type with ID {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request");
        }
    }

    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Delete a crop type", Description = "Soft deletes a crop type. DeletedBy is extracted from JWT token.")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Crop type deleted successfully")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Crop type not found")]
    [SwaggerResponse(StatusCodes.Status401Unauthorized, "User not authenticated")]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var userId = User.GetUserId();
            if (userId == null)
            {
                _logger.LogWarning("No user ID found in JWT token, using default value 1");
                userId = 1;
            }

            var result = await _cropTypeService.DeleteAsync(id, userId.Value);
            if (!result)
                return NotFound($"Crop type with ID {id} not found");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting crop type with ID {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request");
        }
    }
}
