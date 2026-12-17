using PortfolioAPI.Models;

namespace PortfolioAPI.Services
{
    public interface IPortfolioService
    {
        Task<List<Experience>> GetExperiencesAsync();
        Task<Experience?> GetExperienceByIdAsync(string id);
        Task CreateExperienceAsync(Experience experience);
        Task UpdateExperienceAsync(string id, Experience experience);
        Task DeleteExperienceAsync(string id);

        Task<List<Skill>> GetSkillsAsync();
        Task<Skill?> GetSkillByIdAsync(string id);
        Task CreateSkillAsync(Skill skill);
        Task UpdateSkillAsync(string id, Skill skill);
        Task DeleteSkillAsync(string id);

        Task<List<Project>> GetProjectsAsync();
        Task<Project?> GetProjectByIdAsync(string id);
        Task CreateProjectAsync(Project project);
        Task UpdateProjectAsync(string id, Project project);
        Task DeleteProjectAsync(string id);

        Task<List<Contact>> GetContactsAsync();
        Task<Contact?> GetContactByIdAsync(string id);
        Task CreateContactAsync(Contact contact);
        Task UpdateContactAsync(string id, Contact contact);
        Task DeleteContactAsync(string id);
    }
}
