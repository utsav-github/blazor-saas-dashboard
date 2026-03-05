using ProjectManagement.Application.DTOs;

namespace ProjectManagement.Application.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto?> CreateAsync(CreateUserDto dto);
}
