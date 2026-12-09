using AspNetAssignments.Api.Features.User.Query.GetUserById;
using MediatR;

namespace AspNetAssignments.Api.Features.User.Query.GetAllUsers;

public record GetAllUsersQuery() : IRequest<List<UserDto>>;



