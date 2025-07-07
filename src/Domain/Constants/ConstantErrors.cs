namespace Domain.Constants
{
    public class ConstantErrors
    {
        public const string AuthentificationErrorCode = "Authentication.Invalid";

        public const string AuthentificationErrorDescription = "Invalid Credentials";

        public const string UserNotFoundErrorCode = "User.NotFound";

        public const string UserNotFoundErrorDescription = "This user is not found";

        public const string UserDucpilcateEmailCode = "User.DuplicateEmail";

        public const string UserDucpilcateEmailDescription = "Email is already used";

        public const string UserEmailInvalidCode = "User.InvalidEmail";

        public const string UserEmailInvalidDescription = "Email is invalid";

        public const string UserPasswordInvalidCode = "User.InvalidPassword";

        public const string UserPasswordInvalidDescription = "Password must have at least one special Caractere and length of 6";

        public const string UserEnableMfaErrorCode = "User.EnableMfaError";

        public const string UserEnableMfaErrorDescription = "Key cannot be generated";


        public const string UserDeviceInvalidTokenCode = "UserDevice.ExpiredToken";

        public const string UserDeviceInvalidTokenDescription = "FCM Token is expired";


        public const string UserDeviceNoTokensFoundCode = "UserDevice.NoTokensFound";

        public const string UserDeviceNoTokensFoundDescription = "User has no tokens for notifications";



    }
}
