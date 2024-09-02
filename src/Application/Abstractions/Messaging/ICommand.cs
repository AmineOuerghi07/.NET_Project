

using ErrorOr;
using FluentResults;
using MediatR;

namespace Application.Abstractions.Messaging
{
//  this interface reperesent a commande that dosen t return a value!!
    public interface ICommand:IRequest
    {

    }
//  this interface reperesent a commande that dose return a value of type TResponse!!
    public interface ICommand<TResponse>:IRequest<ErrorOr<TResponse>>
    {

    }
/*
  the reason of this is that i can implement this interface with the remainning 
  two interfaces and now i have a way to define generic constaints that can target
  the both implementation of the both commande and this is very practical if we are 
  using somthing like mediatR for the implementation of commande and queries at RunTime
  and we want to implement generic constraint on mediatR pipline behaviors we can achive
  this for all our commands by referancing the IBaseCommande interface and this will take
  care of handeling the two  ICommande interfaces that we have here 
*/
   /* public interface IBaseCommand
    {

    }*/
}
