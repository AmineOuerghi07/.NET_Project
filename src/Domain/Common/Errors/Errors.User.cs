
using Domain.Constants;
using ErrorOr;

namespace Domain.Common.Errors
{
    public static partial class Errors
    {
        public static class User
        {
            public static Error UserNotFound => Error.NotFound(code: ConstantErrors.UserNotFoundErrorCode, description: ConstantErrors.UserNotFoundErrorDescription);
            public static Error DuplicateEmail => Error.Conflict(code: ConstantErrors.UserDucpilcateEmailCode, description: ConstantErrors.UserDucpilcateEmailDescription);

            public static Error InvalidEmail => Error.Validation(code: ConstantErrors.UserEmailInvalidCode, description: ConstantErrors.UserEmailInvalidDescription);

            public static Error PasswordError => Error.Validation(code: ConstantErrors.UserPasswordInvalidCode, description: ConstantErrors.UserPasswordInvalidDescription);

            public static Error EnableMfaError => Error.Unexpected(code: ConstantErrors.UserEnableMfaErrorCode, description: ConstantErrors.UserEnableMfaErrorDescription);
        }
    }
}
