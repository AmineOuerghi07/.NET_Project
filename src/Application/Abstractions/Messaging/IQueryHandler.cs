using ErrorOr;
using MediatR;

namespace Application.Abstractions.Messaging
{
    /*   this is simaler to ICommandHandler
         so what those interfaces alow me to do is to have a specific contract for defining 
         my queries and commands in the application and i have a specific way how i m handling 
         the commande and querys 
     */

    public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, ErrorOr<TResponse>> where TQuery : IQuery<TResponse>
    {
        /* Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken);*/
    }
}
