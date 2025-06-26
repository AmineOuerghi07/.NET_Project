using Application.Abstractions;
using Application.Constants;
using Application.Users.Commands.Login;
using Application.Users.Commands.RefreshToken;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentResults;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Infrastracture.Authentication
{
    public class JwtProvider : IJwtProvider
    {
        private readonly JwtOptions _jwtOptions;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDataProtector _dataProtector;


        public JwtProvider(IOptions<JwtOptions> jwtOptions, IUnitOfWork unitOfWork, IDataProtectionProvider dataProtector)
        {
            _jwtOptions = jwtOptions.Value;
            _unitOfWork = unitOfWork;
            _dataProtector = dataProtector.CreateProtector(ConstantsKeys.REFRESH_KEY);
        }
        public string GenerateJwt(User user)
        {
            IEnumerable<Claim> claims = new List<Claim>
            {
                new (ClaimTypes.Name , user.Id.ToString()),
                new (ClaimTypes.Email,user.Email.Value),
                new (ClaimTypes.Role,user.Status.Value.ToString())
            };
            //SecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
            //SigningCredentials signinCred = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            RsaSecurityKey rsaSecurityKey = GetRsaKey();
            SigningCredentials signingCred = new SigningCredentials(rsaSecurityKey, SecurityAlgorithms.RsaSha256);

            JwtSecurityToken securityToken = new JwtSecurityToken(
            claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                signingCredentials: signingCred);

            string tokenString = new JwtSecurityTokenHandler().WriteToken(securityToken);
            return tokenString;
        }

        private RsaSecurityKey GetRsaKey()
        {
            RSA rsaKey = RSA.Create();
            string xmlKey = File.ReadAllText(_jwtOptions.PrivateKeyPath);
            rsaKey.FromXmlString(xmlKey);
            RsaSecurityKey rsaSecurityKey = new RsaSecurityKey(rsaKey);
            return rsaSecurityKey;
        }

        public string GenerateRefreshToken()
        {
            byte[]? randomNumber = new byte[64];

            using (RandomNumberGenerator numberGenerator = RandomNumberGenerator.Create())
            {
                numberGenerator.GetBytes(randomNumber);
            }

            return Convert.ToBase64String(randomNumber);
        }


        public async Task<LoginResponse> RefreshTokenToUser(RefreshTokenCommand refreshTokenDTO)
        {
            ClaimsPrincipal? principal = GetTokenPrincipal(refreshTokenDTO.Token);

            if (principal?.Identity?.Name is null)
            {
                return null;
            }
            Guid userId = new Guid(principal?.Identity.Name);

            User? user = await _unitOfWork.Users.GetByIdAsync(userId);
            string DecryptedRefreshToken = _dataProtector.Unprotect(refreshTokenDTO.RefreshToken);
            if (user is null || user.RefreshToken.Value != DecryptedRefreshToken || user.RefreshTokenExpiry.Value < DateTime.UtcNow)
            {
                return null;
            }
            string token = GenerateJwt(user);



            string refreshToken = GenerateRefreshToken();
            DateTime refreshTokenExpiry = DateTime.UtcNow.AddDays(1);
            Result<RefreshToken> refreshTokenToBeUpdated = RefreshToken.Create(refreshToken);
            Result<RefreshTokenExpiry> refreshTokenExpiryToBeUpdated = RefreshTokenExpiry.Create(refreshTokenExpiry);
            user.UpdateRefershTokenProperty(refreshTokenToBeUpdated.Value, refreshTokenExpiryToBeUpdated.Value);
            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();
            LoginResponse loginResponse = new LoginResponse(user.Id, user.Email.Value, user.Username.Value, user.Status.Value, token, _dataProtector.Protect(refreshToken));
            return loginResponse;
        }

        private ClaimsPrincipal? GetTokenPrincipal(string token)
        {
            RsaSecurityKey rsaSecurityKey = GetRsaKey();
            TokenValidationParameters? validation = new TokenValidationParameters()
            {
                ValidateActor = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.FromHours(1),
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtOptions.Issuer,
                ValidAudience = _jwtOptions.Audience,
                //IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey))
                IssuerSigningKey = rsaSecurityKey
            };

            return new JwtSecurityTokenHandler().ValidateToken(token, validation, out _);
        }

    }
}
