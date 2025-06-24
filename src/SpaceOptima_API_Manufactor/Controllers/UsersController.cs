using Application.Users.Commands.Create;
using Application.Users.Commands.Delete;
using Application.Users.Commands.EnableMfa;
using Application.Users.Commands.Login;
using Application.Users.Commands.LoginMfa;
using Application.Users.Commands.LoginSSO;
using Application.Users.Commands.RefreshToken;
using Application.Users.Commands.RefreshTokenSSO;
using Application.Users.Commands.Update;
using Application.Users.Querys;
using Domain.Entities;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpaceOptima_API_Manufactor.DTOs;


namespace SpaceOptima_API_Manufactor.Controllers
{
    [Route("api/users")]
    public class UsersController(ISender sender, IMapper mapper) : ApiController
    {

        ISender Sender = sender;
        IMapper Mapper = mapper;

        [HttpPost]
        [ProducesResponseType(typeof(UserDTO), 200)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RegisterUser(CreateUserCommand request, CancellationToken cancellationToken)
        {
            ErrorOr.ErrorOr<User> result = await Sender.Send(request, cancellationToken);
            //var userDTO = Mapper.Map<UserDTO>(result);
            return result.Match(
                result => Ok(UserMappingDTO(result)),
                errors => Problem(errors));
        }
        [HttpPut]
        [Authorize]
        [ProducesResponseType(typeof(UserDTO), 200)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUser(UpdateUserCommand request, CancellationToken cancellationToken)
        {

            ErrorOr.ErrorOr<User> result = await Sender.Send(request, cancellationToken);
            return result.Match(
                result => Ok(UserMappingDTO(result)),
                errors => Problem(errors));
        }
        [HttpDelete]
        [Authorize]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUser(DeleteUserCommand request, CancellationToken cancellationToken)
        {

            ErrorOr.ErrorOr<bool> result = await Sender.Send(request, cancellationToken);
            return result.Match(
                result => Ok(result),
                errors => Problem(errors));
        }
        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(UserDTO), 200)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetUserByID(FindUserByIdQuery qurey, CancellationToken cancellationToken)
        {

            ErrorOr.ErrorOr<User> result = await Sender.Send(qurey, cancellationToken);
            return result.Match(
                result => Ok(UserMappingDTO(result)),
                errors => Problem(errors));

        }

        [HttpPost("userLogin")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> LoginUser(LoginRequest request, CancellationToken cancellationToken)
        {
            LoginCommand command = new LoginCommand(request.email, request.password);
            ErrorOr.ErrorOr<LoginResponse> result = await Sender.Send(command, cancellationToken);
            return result.Match(
                result => Ok(result),
                errors => Problem(errors));
        }
        [HttpPost("refershToken")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> GenerateJWTFromRefershToken(RefreshTokenCommand request, CancellationToken cancellationToken)
        {

            ErrorOr.ErrorOr<LoginResponse> result = await Sender.Send(request, cancellationToken);
            return result.Match(
                result => Ok(result),
                errors => Problem(errors));

        }
        [HttpPost("generateQrCodeUri")]
        [Authorize]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> GenerateQrCodeUri(EnableMfaCommand request, CancellationToken cancellationToken)
        {

            ErrorOr.ErrorOr<string> result = await Sender.Send(request, cancellationToken);
            return result.Match(
                result => Ok(result),
                errors => Problem(errors));

        }
        [HttpPost("loginMfa")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> LoginMfa(LoginMfaCommand request, CancellationToken cancellationToken)
        {

            ErrorOr.ErrorOr<LoginResponse> result = await Sender.Send(request, cancellationToken);
            return result.Match(
                result => Ok(result),
                errors => Problem(errors));

        }

        [HttpPost("loginSSO")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginSSO(LoginSSOCommand request, CancellationToken cancellationToken)
        {

            ErrorOr.ErrorOr<LoginResponse> result = await Sender.Send(request, cancellationToken);
            return result.Match(
                result => Ok(result),
                errors => Problem(errors));

        }
        [HttpPost("refreshAccessSSO")]
        [Authorize]
        public async Task<IActionResult> RefreshAccessSSO(RefreshTokenSSOCommand request, CancellationToken cancellationToken)
        {

            ErrorOr.ErrorOr<LoginResponse> result = await Sender.Send(request, cancellationToken);
            return result.Match(
                result => Ok(result),
                errors => Problem(errors));

        }
        private static UserDTO UserMappingDTO(User user)
        {
            return new UserDTO(user.Id, user.Username.Value, user.Email.Value, user.RefreshToken.Value, user.Password.Value, user.RefreshTokenExpiry.Value, user.Status.Value, user.UserSecretTFA.Value, user.MultiFactorAuthentifiacation.IsEnabled);
        }

    }
}
