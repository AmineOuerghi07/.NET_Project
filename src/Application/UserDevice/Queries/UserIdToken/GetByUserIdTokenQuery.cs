using Application.Abstractions.Messaging;
using Domain.Entities;

namespace Application.Device.Queries.UserIdToken
{
    public sealed record GetByUserIdTokenQuery(
        string Token
        ) : IQuery<UserDevice>;
}
