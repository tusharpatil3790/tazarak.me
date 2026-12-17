using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PortfolioAPI.Controllers;
using PortfolioAPI.Models;
using PortfolioAPI.Services;
using Xunit;

namespace PortfolioAPI.Tests.Controllers;

public class SkillsControllerTests
{
    private readonly Mock<IPortfolioService> _mockService = new();
    private readonly SkillsController _controller;

    public SkillsControllerTests()
    {
        _controller = new SkillsController(_mockService.Object, Mock.Of<ILogger<SkillsController>>());
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithList()
    {
        _mockService.Setup(s => s.GetSkillsAsync())
            .ReturnsAsync(new List<Skill> { TestData.Skill("1"), TestData.Skill("2") });

        var result = await _controller.GetAll();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeAssignableTo<List<Skill>>().Which.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_Returns500_WhenServiceThrows()
    {
        _mockService.Setup(s => s.GetSkillsAsync()).ThrowsAsync(new Exception("Database error"));

        var result = await _controller.GetAll();

        result.Result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetById_ReturnsOkResult_WhenFound()
    {
        _mockService.Setup(s => s.GetSkillByIdAsync("1")).ReturnsAsync(TestData.Skill("1"));

        var result = await _controller.GetById("1");

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeOfType<Skill>().Which.Id.Should().Be("1");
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
        _mockService.Setup(s => s.GetSkillByIdAsync("999")).ReturnsAsync((Skill?)null);

        var result = await _controller.GetById("999");

        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var item = TestData.Skill();
        _mockService.Setup(s => s.CreateSkillAsync(item))
            .Callback(() => item.Id = "1")
            .Returns(Task.CompletedTask);

        var result = await _controller.Create(item);

        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(SkillsController.GetById));
        createdResult.RouteValues!["id"].Should().Be("1");
        createdResult.Value.Should().BeSameAs(item);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenModelIsInvalid()
    {
        _controller.ModelState.AddModelError("Name", "Required");

        var result = await _controller.Create(TestData.Skill());

        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockService.Verify(s => s.CreateSkillAsync(It.IsAny<Skill>()), Times.Never);
    }

    [Fact]
    public async Task Create_Returns500_WhenServiceThrows()
    {
        var item = TestData.Skill();
        _mockService.Setup(s => s.CreateSkillAsync(item)).ThrowsAsync(new Exception("Database error"));

        var result = await _controller.Create(item);

        result.Result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_AndSetsId()
    {
        var item = TestData.Skill();
        _mockService.Setup(s => s.GetSkillByIdAsync("1")).ReturnsAsync(TestData.Skill("1"));

        var result = await _controller.Update("1", item);

        result.Should().BeOfType<NoContentResult>();
        item.Id.Should().Be("1");
        _mockService.Verify(s => s.UpdateSkillAsync("1", item), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenIdIsEmpty()
    {
        var result = await _controller.Update("", TestData.Skill());

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenModelIsInvalid()
    {
        _controller.ModelState.AddModelError("Name", "Required");

        var result = await _controller.Update("1", TestData.Skill());

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenMissing()
    {
        _mockService.Setup(s => s.GetSkillByIdAsync("999")).ReturnsAsync((Skill?)null);

        var result = await _controller.Update("999", TestData.Skill());

        result.Should().BeOfType<NotFoundResult>();
        _mockService.Verify(s => s.UpdateSkillAsync(It.IsAny<string>(), It.IsAny<Skill>()), Times.Never);
    }

    [Fact]
    public async Task Update_Returns500_WhenServiceThrows()
    {
        var item = TestData.Skill();
        _mockService.Setup(s => s.GetSkillByIdAsync("1")).ReturnsAsync(TestData.Skill("1"));
        _mockService.Setup(s => s.UpdateSkillAsync("1", item)).ThrowsAsync(new Exception("Update failed"));

        var result = await _controller.Update("1", item);

        result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenFound()
    {
        _mockService.Setup(s => s.GetSkillByIdAsync("1")).ReturnsAsync(TestData.Skill("1"));

        var result = await _controller.Delete("1");

        result.Should().BeOfType<NoContentResult>();
        _mockService.Verify(s => s.DeleteSkillAsync("1"), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenMissing()
    {
        _mockService.Setup(s => s.GetSkillByIdAsync("999")).ReturnsAsync((Skill?)null);

        var result = await _controller.Delete("999");

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Delete_Returns500_WhenServiceThrows()
    {
        _mockService.Setup(s => s.GetSkillByIdAsync("1")).ReturnsAsync(TestData.Skill("1"));
        _mockService.Setup(s => s.DeleteSkillAsync("1")).ThrowsAsync(new Exception("Delete failed"));

        var result = await _controller.Delete("1");

        result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }
}
