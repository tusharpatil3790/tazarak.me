using PortfolioAPI.Models;

namespace PortfolioAPI.Tests;

/// <summary>Builds model instances with every required member set.</summary>
internal static class TestData
{
    public static Contact Contact(string? id = null, string name = "John Doe", string email = "john@example.com") => new()
    {
        Id = id,
        Name = name,
        Email = email,
        Subject = "Hello",
        Message = "Hello there!"
    };

    public static Experience Experience(string? id = null, string title = "Developer", string company = "Tech Corp") => new()
    {
        Id = id,
        Title = title,
        Company = company,
        StartDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        Description = "Built things"
    };

    public static Project Project(string? id = null, string title = "Portfolio Website") => new()
    {
        Id = id,
        Title = title,
        Description = "Personal portfolio"
    };

    public static Skill Skill(string? id = null, string name = "C#", int proficiency = 5) => new()
    {
        Id = id,
        Name = name,
        Category = "Languages",
        Proficiency = proficiency
    };
}
