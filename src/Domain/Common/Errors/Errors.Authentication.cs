
using Domain.Constants;
using ErrorOr;

namespace Domain.Common.Errors
{
    public static partial class Errors
    {
        public static class Authentication
        {
            public static Error InvalidCrendentials => Error.Validation(code: ConstantErrors.AuthentificationErrorCode, description: ConstantErrors.AuthentificationErrorDescription);
        }
    }
}
