using MediatR;

namespace AspNetAssignments.Api.Features.User.Command.CreateUser;

public record CreateUserCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string Role
) : IRequest<Guid>;



