/*

using Application.Users.Commands.Create;
using Application.Users.Commands.Delete;
using Application.Users.Commands.EnableMfa;
using Application.Users.Commands.Login;
using Application.Users.Commands.LoginMfa;
using Application.Users.Commands.RefershToken;
using Application.Users.Commands.Update;
using Application.Users.Querys;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Abstractions;

namespace Presentation.Controllers
{
    [Route("api/Users")]
    public sealed class UserController :ApiController
    {

        
     public  UserController(ISender sender) : base(sender) { }

        [HttpPost]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> RegisterUser(CreateUserCommand request,CancellationToken cancellationToken )
        { 
            var result =await Sender.Send(request, cancellationToken);
            return result.IsSuccess?Ok(result.IsSuccess) : BadRequest(result.Errors);
        }
      [HttpPut]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> UpdateUser(UpdateUserCommand request, CancellationToken cancellationToken)
        {
        
            var result = await Sender.Send(request, cancellationToken);
            return result.IsSuccess ? Ok(result.IsSuccess) : BadRequest(result.Errors);
        }
        [HttpDelete]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> DeleteUser(DeleteUserCommand request, CancellationToken cancellationToken)
        {

            var result = await Sender.Send(request, cancellationToken);
            return result.IsSuccess ? Ok(result.IsSuccess) : BadRequest(result.Errors);
        }
        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(User), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> GetUserByID(FindUserByIdQuery qurey, CancellationToken cancellationToken)
        {

            var result = await Sender.Send(qurey, cancellationToken);
            return result is null ? BadRequest() : Ok(result);

        }
       
        [HttpPost("UserLogin")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult>LoginUser(LoginRequest request, CancellationToken cancellationToken)
        {
            LoginCommand command = new LoginCommand(request.email,request.password);
            var result = await Sender.Send(command, cancellationToken);
            return result.Match(
                result => Ok(result),
                _ => Problem())
        }
        [HttpPost("RefershToken")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> GenerateJWTFromRefershToken(RefreshTokenCommand request, CancellationToken cancellationToken)
        {

            var result = await Sender.Send(request, cancellationToken);
            return result is null ? BadRequest() : Ok(result.Value);

        }
        [HttpPost("GenerateQrCodeUri")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> GenerateQrCodeUri(EnableMfaCommand request, CancellationToken cancellationToken)
        {

            var result = await Sender.Send(request, cancellationToken);
            return result is null ? BadRequest() : Ok(result.Value);

        }
        [HttpPost("LoginMfa")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> LoginMfa(LoginMfaCommand request, CancellationToken cancellationToken)
        {

            var result = await Sender.Send(request, cancellationToken);
            return result is null ? BadRequest() : Ok(result.Value);

        }


    }
}
*/