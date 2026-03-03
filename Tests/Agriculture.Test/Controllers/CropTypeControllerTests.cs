using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Agriculture.Dtos;
using Agriculture.Services.Interfaces;
using AgricultureApi.Controllers;
using System.Security.Claims;

namespace Agriculture.Test.Controllers;

[TestClass]
public class CropTypeControllerTests
{
    private Mock<ICropTypeService> _mockService = null!;
    private Mock<ILogger<CropTypeController>> _mockLogger = null!;
    private CropTypeController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<ICropTypeService>();
        _mockLogger = new Mock<ILogger<CropTypeController>>();
        _controller = new CropTypeController(_mockService.Object, _mockLogger.Object);

        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1")
        }));
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [TestMethod]
    public async Task GetAllAsync_ReturnsOkResult_WithPagedCropTypes()
    {
        // Arrange
        var cropTypes = new List<CropTypeDto>
        {
            new() { Id = 1, Name = "Wheat", CreatedBy = 1, CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Name = "Rice", CreatedBy = 1, CreatedAt = DateTime.UtcNow }
        };
        var pagedResult = new PagedModel<CropTypeDto>
        {
            Items = cropTypes,
            TotalItems = 2,
            CurrentPage = 1
        };
        _mockService.Setup(s => s.GetAllAsync(null, SortOrder.Asc, 1, 10)).ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAllAsync(null, SortOrder.Asc, 1, 10);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var returned = okResult.Value as PagedModel<CropTypeDto>;
        Assert.IsNotNull(returned);
        Assert.AreEqual(2, returned.Items.Count());
        Assert.AreEqual(2, returned.TotalItems);
    }

    [TestMethod]
    public async Task GetActive_ReturnsOkResult_WithActiveCropTypes()
    {
        // Arrange
        var active = new List<CropTypeDto>
        {
            new() { Id = 1, Name = "Wheat", CreatedBy = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false }
        };
        _mockService.Setup(s => s.GetActiveAsync()).ReturnsAsync(active);

        // Act
        var result = await _controller.GetActive();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var returned = okResult.Value as IEnumerable<CropTypeDto>;
        Assert.AreEqual(1, returned?.Count());
        Assert.IsFalse(returned?.First().IsDeleted);
    }

    [TestMethod]
    public async Task GetById_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var cropType = new CropTypeDto { Id = 1, Name = "Wheat", CreatedBy = 1, CreatedAt = DateTime.UtcNow };
        _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(cropType);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var returned = okResult.Value as CropTypeDto;
        Assert.AreEqual(1, returned?.Id);
    }

    [TestMethod]
    public async Task GetById_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        _mockService.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((CropTypeDto?)null);

        // Act
        var result = await _controller.GetById(999);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public async Task Create_WithValidData_ReturnsCreatedResult()
    {
        // Arrange
        var createDto = new CropTypeCreateDto { Name = "Wheat", CreatedBy = 1 };
        var created = new CropTypeDto
        {
            Id = 1,
            Name = "Wheat",
            CreatedBy = 1,
            CreatedAt = DateTime.UtcNow
        };
        _mockService.Setup(s => s.CreateAsync(It.IsAny<CropTypeDto>())).ReturnsAsync(created);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(CreatedAtActionResult));
        var createdResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        var returned = createdResult.Value as CropTypeDto;
        Assert.AreEqual(1, returned?.Id);
        Assert.AreEqual("Wheat", returned?.Name);
    }

    [TestMethod]
    public async Task Update_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var updateDto = new CropTypeUpdateDto { Name = "UpdatedWheat" };
        var updated = new CropTypeDto
        {
            Id = 1,
            Name = "UpdatedWheat",
            CreatedBy = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedAt = DateTime.UtcNow
        };
        _mockService.Setup(s => s.UpdateAsync(1, It.IsAny<CropTypeDto>())).ReturnsAsync(updated);

        // Act
        var result = await _controller.Update(1, updateDto);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var returned = okResult.Value as CropTypeDto;
        Assert.AreEqual("UpdatedWheat", returned?.Name);
    }

    [TestMethod]
    public async Task Update_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var updateDto = new CropTypeUpdateDto { Name = "UpdatedWheat" };
        _mockService.Setup(s => s.UpdateAsync(999, It.IsAny<CropTypeDto>())).ReturnsAsync((CropTypeDto?)null);

        // Act
        var result = await _controller.Update(999, updateDto);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public async Task Delete_WithValidId_ReturnsNoContent()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteAsync(1, 1)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Delete_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteAsync(999, 1)).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(999);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public async Task Delete_SetsDeletedByFromJwt()
    {
        // Arrange
        var userId = 1;
        _mockService.Setup(s => s.DeleteAsync(1, userId)).ReturnsAsync(true);

        // Act
        await _controller.Delete(1);

        // Assert
        _mockService.Verify(s => s.DeleteAsync(1, userId), Times.Once);
    }
}
