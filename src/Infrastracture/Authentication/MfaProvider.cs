
using Application.Abstractions;
using Domain.Repositories;

using Domain.Entities;
using Google.Authenticator;
using System.Security.Cryptography;
using Domain.ValueObjects;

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
            var tfa = new TwoFactorAuthenticator();
            User? user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }
            if (user.UserSecretTFA.Value == null|| user.UserSecretTFA.Value=="")
            {
                var userSecretTFA = UserSecretTFA.Create(GenerateSecretTFA());

                user.SetUserSecret(userSecretTFA.Value);
                _unitOfWork.Users.Update(user);
                await _unitOfWork.CompleteAsync();
            }

            var secretKey = user.UserSecretTFA.Value + id;

            var setupInfo = tfa.GenerateSetupCode("Space Optima", id.ToString(), secretKey, false, 300);

            
          

            return setupInfo.ManualEntryKey;
        }

        public async Task<User?> ValidateTwoFactorPin(Guid id, string passcode)
        {
            var tfa = new TwoFactorAuthenticator();

            var user = await _unitOfWork.Users.GetByIdAsync(id);
            var secretKey = user.UserSecretTFA.Value + Convert.ToString(id);
            var valid = tfa.ValidateTwoFactorPIN(secretKey, passcode);
            
            if (valid && passcode == tfa.GetCurrentPIN(secretKey))
            {
                return user;
            }

            return null;
        }

        private string GenerateSecretTFA()
        {
            var randomNumber = new byte[64];

            using (var numberGenerator = RandomNumberGenerator.Create())
            {
                numberGenerator.GetBytes(randomNumber);
            }

            return Convert.ToBase64String(randomNumber);
        }
    }
}
