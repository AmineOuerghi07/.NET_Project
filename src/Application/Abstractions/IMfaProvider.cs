using Domain.Entities;

namespace Application.Abstractions
{
    public  interface IMfaProvider
    {
        public Task<string> GenerateQrCodeUri(Guid id);

        public Task<User ?> ValidateTwoFactorPin(Guid id, string passcode);


    }
}
