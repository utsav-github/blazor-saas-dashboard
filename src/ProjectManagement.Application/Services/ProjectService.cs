using ProjectManagement.Application.DTOs;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;

namespace ProjectManagement.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;

    public ProjectService(IProjectRepository projectRepository, IUserRepository userRepository)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllAsync()
    {
        var projects = await _projectRepository.GetAllAsync();
        return projects.Select(p => MapToDto(p));
    }

    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        return project == null ? null : MapToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            Status = dto.Status,
            OwnerId = dto.OwnerId,
            CreatedDate = DateTime.UtcNow
        };
        var created = await _projectRepository.CreateAsync(project);
        // reload with owner
        var full = await _projectRepository.GetByIdAsync(created.Id);
        return MapToDto(full!);
    }

    public async Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto dto)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null) return null;
        project.Name = dto.Name;
        project.Description = dto.Description;
        project.Status = dto.Status;
        project.OwnerId = dto.OwnerId;
        var updated = await _projectRepository.UpdateAsync(project);
        var full = await _projectRepository.GetByIdAsync(updated.Id);
        return MapToDto(full!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null) return false;
        await _projectRepository.DeleteAsync(id);
        return true;
    }

    private static ProjectDto MapToDto(Project p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Status = p.Status.ToString(),
        OwnerId = p.OwnerId,
        OwnerName = p.Owner?.Name ?? string.Empty,
        CreatedDate = p.CreatedDate
    };
}
