
using Application.Abstractions.Messaging;
using Domain.Entities;
using ErrorOr;

namespace Application.Users.Querys
{
     public sealed record FindUserByIdQuery(Guid id):IQuery<ErrorOr<User>>;



}
