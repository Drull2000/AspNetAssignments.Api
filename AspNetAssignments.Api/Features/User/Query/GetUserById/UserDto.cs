namespace AspNetAssignments.Api.Features.User.Query.GetUserById;

public record UserDto(
    Guid Id,
    string FirstName,
    string Email,
    string Role,
    DateTime CreatedAt
);



