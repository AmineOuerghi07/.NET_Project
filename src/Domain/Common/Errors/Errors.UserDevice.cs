using Domain.Constants;
using ErrorOr;

namespace Domain.Common.Errors
{
    public static partial class Errors
    {
        public static class UserDevice
        {
            public static Error UserDeviceInvalidToken => Error.Failure(ConstantErrors.UserDeviceInvalidTokenCode, ConstantErrors.UserDeviceInvalidTokenDescription);

            public static Error UserDeviceNoTokensFound => Error.NotFound(ConstantErrors.UserDeviceNoTokensFoundCode, ConstantErrors.UserDeviceNoTokensFoundDescription);
        }
    }
}
