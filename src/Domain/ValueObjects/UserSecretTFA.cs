
using Domain.Primitives;
using FluentResults;

namespace Domain.ValueObjects
{
    public class UserSecretTFA :  ValueObject
    {
        public string Value;

        private UserSecretTFA(string value)
        {
            Value = value;
        }

        public override IEnumerable<object> getAtomicValues()
        {
            yield return Value;
        }

        public static Result<UserSecretTFA> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Fail(new Error("UserSecretTFA.Empty"));
            }
            return new UserSecretTFA(value);
        }

        private UserSecretTFA()
        {
            Value = "not set yet";
        }
    }
}
