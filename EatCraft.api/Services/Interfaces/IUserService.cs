using EatCraft.api.DTOs.Users;

namespace EatCraft.api.Services.Interfaces;

public interface IUserService
{
    Task CreateUserAsync(UserRequest userRequest, CancellationToken cancellationToken);
    Task UpdateUserAsync(UserRequest userRequest, CancellationToken cancellationToken);
    Task<ProfileResponse> GetProfileAsync(CancellationToken cancellationToken);
}
