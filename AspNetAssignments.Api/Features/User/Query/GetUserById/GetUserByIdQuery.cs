using MediatR;

namespace AspNetAssignments.Api.Features.User.Query.GetUserById;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;



