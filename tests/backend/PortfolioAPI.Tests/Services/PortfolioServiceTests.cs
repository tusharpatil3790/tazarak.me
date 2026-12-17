using FluentAssertions;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Moq;
using PortfolioAPI.Models;
using PortfolioAPI.Services;
using Xunit;

namespace PortfolioAPI.Tests.Services;

public class PortfolioServiceTests
{
    private readonly Mock<IMongoDatabase> _mockDatabase = new();
    private readonly PortfolioService _service;

    public PortfolioServiceTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["MongoDb:DatabaseName"] = "test_db" })
            .Build();

        var mockClient = new Mock<IMongoClient>();
        mockClient.Setup(c => c.GetDatabase("test_db", null)).Returns(_mockDatabase.Object);

        _service = new PortfolioService(mockClient.Object, configuration);
    }

    private Mock<IMongoCollection<T>> SetupCollection<T>(string name, IEnumerable<T>? findResults = null)
    {
        var mockCollection = new Mock<IMongoCollection<T>>();
        var items = (findResults ?? Enumerable.Empty<T>()).ToList();

        var mockCursor = new Mock<IAsyncCursor<T>>();
        mockCursor.Setup(c => c.Current).Returns(items);
        mockCursor.SetupSequence(c => c.MoveNext(It.IsAny<CancellationToken>())).Returns(true).Returns(false);
        mockCursor.SetupSequence(c => c.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true).ReturnsAsync(false);

        mockCollection
            .Setup(c => c.FindAsync(It.IsAny<FilterDefinition<T>>(), It.IsAny<FindOptions<T, T>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);

        _mockDatabase.Setup(d => d.GetCollection<T>(name, null)).Returns(mockCollection.Object);
        return mockCollection;
    }

    [Fact]
    public void Constructor_UsesDefaultDatabaseName_WhenNotConfigured()
    {
        var mockClient = new Mock<IMongoClient>();
        mockClient.Setup(c => c.GetDatabase("portfolio_db", null)).Returns(_mockDatabase.Object);

        _ = new PortfolioService(mockClient.Object, new ConfigurationBuilder().Build());

        mockClient.Verify(c => c.GetDatabase("portfolio_db", null), Times.Once);
    }

    // Experiences

    [Fact]
    public async Task GetExperiencesAsync_ReturnsAll()
    {
        SetupCollection("experiences", new[] { TestData.Experience("1"), TestData.Experience("2", "Senior Developer") });

        var result = await _service.GetExperiencesAsync();

        result.Should().HaveCount(2);
        result[0].Title.Should().Be("Developer");
    }

    [Fact]
    public async Task GetExperienceByIdAsync_ReturnsItem_WhenFound()
    {
        SetupCollection("experiences", new[] { TestData.Experience("1") });

        var result = await _service.GetExperienceByIdAsync("1");

        result.Should().NotBeNull();
        result!.Id.Should().Be("1");
    }

    [Fact]
    public async Task GetExperienceByIdAsync_ReturnsNull_WhenMissing()
    {
        SetupCollection<Experience>("experiences");

        var result = await _service.GetExperienceByIdAsync("999");

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateExperienceAsync_InsertsDocument()
    {
        var collection = SetupCollection<Experience>("experiences");
        var item = TestData.Experience();

        await _service.CreateExperienceAsync(item);

        collection.Verify(c => c.InsertOneAsync(item, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateExperienceAsync_ReplacesDocument_AndBumpsUpdatedAt()
    {
        var collection = SetupCollection<Experience>("experiences");
        var item = TestData.Experience("1");
        item.UpdatedAt = DateTime.UtcNow.AddDays(-1);

        await _service.UpdateExperienceAsync("1", item);

        item.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        collection.Verify(c => c.ReplaceOneAsync(It.IsAny<FilterDefinition<Experience>>(), item, It.IsAny<ReplaceOptions>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteExperienceAsync_DeletesDocument()
    {
        var collection = SetupCollection<Experience>("experiences");

        await _service.DeleteExperienceAsync("1");

        collection.Verify(c => c.DeleteOneAsync(It.IsAny<FilterDefinition<Experience>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // Skills

    [Fact]
    public async Task GetSkillsAsync_ReturnsAll()
    {
        SetupCollection("skills", new[] { TestData.Skill("1"), TestData.Skill("2", "JavaScript") });

        var result = await _service.GetSkillsAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetSkillByIdAsync_ReturnsItem_WhenFound()
    {
        SetupCollection("skills", new[] { TestData.Skill("1") });

        var result = await _service.GetSkillByIdAsync("1");

        result!.Name.Should().Be("C#");
    }

    [Fact]
    public async Task CreateSkillAsync_InsertsDocument()
    {
        var collection = SetupCollection<Skill>("skills");
        var item = TestData.Skill();

        await _service.CreateSkillAsync(item);

        collection.Verify(c => c.InsertOneAsync(item, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateSkillAsync_ReplacesDocument()
    {
        var collection = SetupCollection<Skill>("skills");
        var item = TestData.Skill("1");

        await _service.UpdateSkillAsync("1", item);

        collection.Verify(c => c.ReplaceOneAsync(It.IsAny<FilterDefinition<Skill>>(), item, It.IsAny<ReplaceOptions>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteSkillAsync_DeletesDocument()
    {
        var collection = SetupCollection<Skill>("skills");

        await _service.DeleteSkillAsync("1");

        collection.Verify(c => c.DeleteOneAsync(It.IsAny<FilterDefinition<Skill>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // Projects

    [Fact]
    public async Task GetProjectsAsync_ReturnsAll()
    {
        SetupCollection("projects", new[] { TestData.Project("1"), TestData.Project("2", "E-commerce App") });

        var result = await _service.GetProjectsAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetProjectByIdAsync_ReturnsItem_WhenFound()
    {
        SetupCollection("projects", new[] { TestData.Project("1") });

        var result = await _service.GetProjectByIdAsync("1");

        result!.Title.Should().Be("Portfolio Website");
    }

    [Fact]
    public async Task CreateProjectAsync_InsertsDocument()
    {
        var collection = SetupCollection<Project>("projects");
        var item = TestData.Project();

        await _service.CreateProjectAsync(item);

        collection.Verify(c => c.InsertOneAsync(item, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProjectAsync_ReplacesDocument()
    {
        var collection = SetupCollection<Project>("projects");
        var item = TestData.Project("1");

        await _service.UpdateProjectAsync("1", item);

        collection.Verify(c => c.ReplaceOneAsync(It.IsAny<FilterDefinition<Project>>(), item, It.IsAny<ReplaceOptions>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteProjectAsync_DeletesDocument()
    {
        var collection = SetupCollection<Project>("projects");

        await _service.DeleteProjectAsync("1");

        collection.Verify(c => c.DeleteOneAsync(It.IsAny<FilterDefinition<Project>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // Contacts

    [Fact]
    public async Task GetContactsAsync_ReturnsAll_WithDescendingCreatedAtSort()
    {
        var collection = SetupCollection("contacts", new[] { TestData.Contact("2"), TestData.Contact("1") });

        var result = await _service.GetContactsAsync();

        result.Should().HaveCount(2);
        collection.Verify(c => c.FindAsync(
            It.IsAny<FilterDefinition<Contact>>(),
            It.Is<FindOptions<Contact, Contact>>(o => o.Sort != null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetContactByIdAsync_ReturnsItem_WhenFound()
    {
        SetupCollection("contacts", new[] { TestData.Contact("1") });

        var result = await _service.GetContactByIdAsync("1");

        result!.Email.Should().Be("john@example.com");
    }

    [Fact]
    public async Task CreateContactAsync_InsertsDocument()
    {
        var collection = SetupCollection<Contact>("contacts");
        var item = TestData.Contact();

        await _service.CreateContactAsync(item);

        collection.Verify(c => c.InsertOneAsync(item, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateContactAsync_ReplacesDocument()
    {
        var collection = SetupCollection<Contact>("contacts");
        var item = TestData.Contact("1");

        await _service.UpdateContactAsync("1", item);

        collection.Verify(c => c.ReplaceOneAsync(It.IsAny<FilterDefinition<Contact>>(), item, It.IsAny<ReplaceOptions>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteContactAsync_DeletesDocument()
    {
        var collection = SetupCollection<Contact>("contacts");

        await _service.DeleteContactAsync("1");

        collection.Verify(c => c.DeleteOneAsync(It.IsAny<FilterDefinition<Contact>>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
