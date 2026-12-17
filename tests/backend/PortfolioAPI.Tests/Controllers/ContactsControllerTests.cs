using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PortfolioAPI.Controllers;
using PortfolioAPI.Models;
using PortfolioAPI.Services;
using Xunit;

namespace PortfolioAPI.Tests.Controllers;

public class ContactsControllerTests
{
    private readonly Mock<IPortfolioService> _mockService = new();
    private readonly Mock<IEmailService> _mockEmailService = new();
    private readonly ContactsController _controller;

    public ContactsControllerTests()
    {
        _controller = new ContactsController(
            _mockService.Object,
            _mockEmailService.Object,
            Mock.Of<ILogger<ContactsController>>());
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithListOfContacts()
    {
        var contacts = new List<Contact> { TestData.Contact("1"), TestData.Contact("2", "Jane Smith", "jane@example.com") };
        _mockService.Setup(s => s.GetContactsAsync()).ReturnsAsync(contacts);

        var result = await _controller.GetAll();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeAssignableTo<List<Contact>>().Which.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_Returns500_WhenServiceThrows()
    {
        _mockService.Setup(s => s.GetContactsAsync()).ThrowsAsync(new Exception("Database connection failed"));

        var result = await _controller.GetAll();

        result.Result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task SubmitContactForm_SavesContactAndSendsEmail()
    {
        var contact = TestData.Contact();

        var result = await _controller.SubmitContactForm(contact);

        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(ContactsController.GetAll));
        createdResult.Value.Should().BeSameAs(contact);
        _mockService.Verify(s => s.CreateContactAsync(contact), Times.Once);
        _mockEmailService.Verify(e => e.SendContactFormEmailAsync(
            contact.Name, contact.Email, contact.Subject, contact.Message, contact.Phone), Times.Once);
    }

    [Fact]
    public async Task SubmitContactForm_ReturnsBadRequest_WhenModelIsInvalid()
    {
        _controller.ModelState.AddModelError("Email", "Required");

        var result = await _controller.SubmitContactForm(TestData.Contact());

        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockService.Verify(s => s.CreateContactAsync(It.IsAny<Contact>()), Times.Never);
    }

    [Fact]
    public async Task SubmitContactForm_Returns500_WhenServiceThrows()
    {
        var contact = TestData.Contact();
        _mockService.Setup(s => s.CreateContactAsync(contact)).ThrowsAsync(new Exception("Database error"));

        var result = await _controller.SubmitContactForm(contact);

        result.Result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
        _mockEmailService.Verify(e => e.SendContactFormEmailAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>()), Times.Never);
    }

    [Fact]
    public async Task SubmitContactForm_Returns500_WhenEmailFails()
    {
        var contact = TestData.Contact();
        _mockEmailService
            .Setup(e => e.SendContactFormEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>()))
            .ThrowsAsync(new Exception("SMTP failed"));

        var result = await _controller.SubmitContactForm(contact);

        result.Result.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(500);
        _mockService.Verify(s => s.CreateContactAsync(contact), Times.Once);
    }

    [Fact]
    public async Task MarkAsRead_SetsIsReadAndReturnsNoContent()
    {
        var contact = TestData.Contact("1");
        _mockService.Setup(s => s.GetContactByIdAsync("1")).ReturnsAsync(contact);

        var result = await _controller.MarkAsRead("1");

        result.Should().BeOfType<NoContentResult>();
        contact.IsRead.Should().BeTrue();
        _mockService.Verify(s => s.UpdateContactAsync("1", contact), Times.Once);
    }

    [Fact]
    public async Task MarkAsRead_ReturnsNotFound_WhenContactDoesNotExist()
    {
        _mockService.Setup(s => s.GetContactByIdAsync("999")).ReturnsAsync((Contact?)null);

        var result = await _controller.MarkAsRead("999");

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task MarkAsRead_ReturnsBadRequest_WhenIdIsEmpty()
    {
        var result = await _controller.MarkAsRead("");

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenDeleteSuccessful()
    {
        _mockService.Setup(s => s.GetContactByIdAsync("1")).ReturnsAsync(TestData.Contact("1"));

        var result = await _controller.Delete("1");

        result.Should().BeOfType<NoContentResult>();
        _mockService.Verify(s => s.DeleteContactAsync("1"), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenContactDoesNotExist()
    {
        _mockService.Setup(s => s.GetContactByIdAsync("999")).ReturnsAsync((Contact?)null);

        var result = await _controller.Delete("999");

        result.Should().BeOfType<NotFoundResult>();
        _mockService.Verify(s => s.DeleteContactAsync(It.IsAny<string>()), Times.Never);
    }
}
