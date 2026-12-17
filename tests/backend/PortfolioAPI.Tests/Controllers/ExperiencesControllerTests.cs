using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PortfolioAPI.Controllers;
using PortfolioAPI.Models;
using PortfolioAPI.Services;
using Xunit;

namespace PortfolioAPI.Tests.Controllers;

public class ExperiencesControllerTests
{
    private readonly Mock<IPortfolioService> _mockService = new();
    private readonly ExperiencesController _controller;

    public ExperiencesControllerTests()
    {
        _controller = new ExperiencesController(_mockService.Object, Mock.Of<ILogger<ExperiencesController>>());
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithList()
    {
        _mockService.Setup(s => s.GetExperiencesAsync())
            .ReturnsAsync(new List<Experience> { TestData.Experience("1"), TestData.Experience("2") });

        var result = await _controller.GetAll();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeAssignableTo<List<Experience>>().Which.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_Returns500_WhenServiceThrows()
    {
        _mockService.Setup(s => s.GetExperiencesAsync()).ThrowsAsync(new Exception("Database error"));

        var result = await _controller.GetAll();

        result.Result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetById_ReturnsOkResult_WhenFound()
    {
        _mockService.Setup(s => s.GetExperienceByIdAsync("1")).ReturnsAsync(TestData.Experience("1"));

        var result = await _controller.GetById("1");

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeOfType<Experience>().Which.Id.Should().Be("1");
    }

    [Fact]
    public async Task GetById_ReturnsBadRequest_WhenIdIsEmpty()
    {
        var result = await _controller.GetById("");

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        _mockService.Setup(s => s.GetExperienceByIdAsync("999")).ReturnsAsync((Experience?)null);

        var result = await _controller.GetById("999");

        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var item = TestData.Experience();
        _mockService.Setup(s => s.CreateExperienceAsync(item))
            .Callback(() => item.Id = "1")
            .Returns(Task.CompletedTask);

        var result = await _controller.Create(item);

        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(ExperiencesController.GetById));
        createdResult.RouteValues!["id"].Should().Be("1");
        createdResult.Value.Should().BeSameAs(item);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenModelIsInvalid()
    {
        _controller.ModelState.AddModelError("Title", "Required");

        var result = await _controller.Create(TestData.Experience());

        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockService.Verify(s => s.CreateExperienceAsync(It.IsAny<Experience>()), Times.Never);
    }

    [Fact]
    public async Task Create_Returns500_WhenServiceThrows()
    {
        var item = TestData.Experience();
        _mockService.Setup(s => s.CreateExperienceAsync(item)).ThrowsAsync(new Exception("Database error"));

        var result = await _controller.Create(item);

        result.Result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_AndSetsId()
    {
        var item = TestData.Experience();
        _mockService.Setup(s => s.GetExperienceByIdAsync("1")).ReturnsAsync(TestData.Experience("1"));

        var result = await _controller.Update("1", item);

        result.Should().BeOfType<NoContentResult>();
        item.Id.Should().Be("1");
        _mockService.Verify(s => s.UpdateExperienceAsync("1", item), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenIdIsEmpty()
    {
        var result = await _controller.Update("", TestData.Experience());

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenModelIsInvalid()
    {
        _controller.ModelState.AddModelError("Title", "Required");

        var result = await _controller.Update("1", TestData.Experience());

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenMissing()
    {
        _mockService.Setup(s => s.GetExperienceByIdAsync("999")).ReturnsAsync((Experience?)null);

        var result = await _controller.Update("999", TestData.Experience());

        result.Should().BeOfType<NotFoundResult>();
        _mockService.Verify(s => s.UpdateExperienceAsync(It.IsAny<string>(), It.IsAny<Experience>()), Times.Never);
    }

    [Fact]
    public async Task Update_Returns500_WhenServiceThrows()
    {
        var item = TestData.Experience();
        _mockService.Setup(s => s.GetExperienceByIdAsync("1")).ReturnsAsync(TestData.Experience("1"));
        _mockService.Setup(s => s.UpdateExperienceAsync("1", item)).ThrowsAsync(new Exception("Update failed"));

        var result = await _controller.Update("1", item);

        result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenFound()
    {
        _mockService.Setup(s => s.GetExperienceByIdAsync("1")).ReturnsAsync(TestData.Experience("1"));

        var result = await _controller.Delete("1");

        result.Should().BeOfType<NoContentResult>();
        _mockService.Verify(s => s.DeleteExperienceAsync("1"), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenMissing()
    {
        _mockService.Setup(s => s.GetExperienceByIdAsync("999")).ReturnsAsync((Experience?)null);

        var result = await _controller.Delete("999");

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Delete_Returns500_WhenServiceThrows()
    {
        _mockService.Setup(s => s.GetExperienceByIdAsync("1")).ReturnsAsync(TestData.Experience("1"));
        _mockService.Setup(s => s.DeleteExperienceAsync("1")).ThrowsAsync(new Exception("Delete failed"));

        var result = await _controller.Delete("1");

        result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }
}
