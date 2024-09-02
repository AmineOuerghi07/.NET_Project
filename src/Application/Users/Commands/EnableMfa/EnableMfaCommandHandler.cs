using Application.Abstractions;
using Application.Abstractions.Messaging;
using Domain.Common.Errors;
using Domain.Repositories;
using ErrorOr;

namespace Application.Users.Commands.EnableMfa
{
    public class EnableMfaCommandHandler : ICommandHandler<EnableMfaCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMfaProvider _mfaProvider;


        public EnableMfaCommandHandler(IUnitOfWork unitOfWork, IMfaProvider mfaProvider)
        {

            _mfaProvider = mfaProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<string>> Handle(EnableMfaCommand request, CancellationToken cancellationToken)
        {
            string QrCodeUri = await _mfaProvider.GenerateQrCodeUri(request.Id);
            if (QrCodeUri == null)
            {
                return Errors.User.EnableMfaError;
            }
            return QrCodeUri;
        }
    }
}
