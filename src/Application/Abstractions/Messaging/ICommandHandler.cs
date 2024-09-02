

using ErrorOr;
using FluentResults;
using MediatR;

namespace Application.Abstractions.Messaging
{
    /*
     * this is going to be a generic interface  accepting a TCommand argument 
     * it s going to have one methode inside Handel that have a The command and 
     * The cancelationToken because it is an async method 
     * this interface is a great opportionty to make all our command to return 
     * a uniform type so we make them return the Result     
     * also TCommand should be an implemention on ICommand Interface 
     */
    public interface ICommandHandler<TCommand> :IRequestHandler<TCommand> where TCommand :ICommand
    {
        /* Task<Result> Handel(TCommand command, CancellationToken cancellationToken);this methode is already been taken care by IRequestHandler*/
    }

    public interface ICommandHandler<TCommand,TResponse> : IRequestHandler<TCommand, ErrorOr<TResponse>> where TCommand : ICommand<TResponse>
    {
      /*  Task<Result<TResponse>> Handel(TCommand command, CancellationToken cancellationToken); this methode is already been taken care by IRequestHandler*/

    }
}
