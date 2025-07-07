
using ErrorOr;
using MediatR;

namespace Application.Abstractions.Messaging
{
    /*
     * this will be a generic interface just defining what response this 
     * query is returning so it s just a treponse generic argument 
     */
    public interface IQuery<TResponse> : IRequest<ErrorOr<TResponse>>
    {

    }

}
