
using Application.Abstractions;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using Google.Authenticator;
using System.Security.Cryptography;

namespace Infrastracture.Authentication
{
    public class MfaProvider : IMfaProvider
    {

        private readonly IUnitOfWork _unitOfWork;

        public MfaProvider(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<string?> GenerateQrCodeUri(Guid id)
        {
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            User? user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }
            if (user.UserSecretTFA.Value == null || user.UserSecretTFA.Value == "")
            {
                FluentResults.Result<UserSecretTFA> userSecretTFA = UserSecretTFA.Create(GenerateSecretTFA());

                user.SetUserSecret(userSecretTFA.Value);
                _unitOfWork.Users.Update(user);
                await _unitOfWork.CompleteAsync();
            }

            string secretKey = user.UserSecretTFA.Value + id;

            SetupCode setupInfo = tfa.GenerateSetupCode("Space Optima", id.ToString(), secretKey, false, 300);




            return setupInfo.ManualEntryKey;
        }

        public async Task<User?> ValidateTwoFactorPin(Guid id, string passcode)
        {
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();

            User? user = await _unitOfWork.Users.GetByIdAsync(id);
            string secretKey = user.UserSecretTFA.Value + Convert.ToString(id);
            bool valid = tfa.ValidateTwoFactorPIN(secretKey, passcode);

            if (valid && passcode == tfa.GetCurrentPIN(secretKey))
            {
                return user;
            }

            return null;
        }

        private static string GenerateSecretTFA()
        {
            byte[] randomNumber = new byte[64];

            using (RandomNumberGenerator numberGenerator = RandomNumberGenerator.Create())
            {
                numberGenerator.GetBytes(randomNumber);
            }

            return Convert.ToBase64String(randomNumber);
        }
    }
}
