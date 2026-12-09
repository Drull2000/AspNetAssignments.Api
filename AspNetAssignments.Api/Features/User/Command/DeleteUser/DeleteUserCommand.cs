using MediatR;
namespace AspNetAssignments.Api.Features.User.Command.DeleteUser;
public record DeleteUserCommand(Guid Id) : IRequest<bool>;



