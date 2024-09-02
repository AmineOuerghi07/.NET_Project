
using Domain.Primitives;
using FluentResults;

namespace Domain.ValueObjects
{
    public class RefreshToken : ValueObject
    {
        public override IEnumerable<object> getAtomicValues()
        {
            yield return Value;
        }

        private RefreshToken() {
            Value = "Not set yet";
        }
       
        public string Value { get; }

        private RefreshToken(string value)
        {
            Value = value;
        }

        public static Result<RefreshToken> Create(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return Result.Fail<RefreshToken>(new Error("RefershToken.Empty "));
            }
            return new RefreshToken(value);
        }


    }
}
