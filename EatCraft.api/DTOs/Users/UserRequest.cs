namespace EatCraft.api.DTOs.Users;

public record UserRequest
(
    string Name,
    string Email,
    string Password
);
