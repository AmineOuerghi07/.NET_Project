
using Application.Abstractions.Messaging;
using Domain.Entities;

namespace Application.Users.Querys
{
    public sealed record FindUserByIdQuery(Guid id) : IQuery<User>;



}
