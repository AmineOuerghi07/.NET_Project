using Domain.Primitives;
using FluentResults;

namespace Domain.ValueObjects
{
    public sealed class Password : ValueObject
    {
        public override IEnumerable<object> getAtomicValues()
        {
            yield return Value;
        }
        private Password(string value)
        {

            Value = value;
        }

        private Password()
        {

        }

        public string Value { get; }
        public const int MIN_LENGHT = 6;
        public static Result<Password> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Fail<Password>(new Error("Password.Empty "));
            }
            if (value.Length < MIN_LENGHT)
            {
                return Result.Fail<Password>(new Error("Password is Too Short"));
            }
            if (!value.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                return Result.Fail<Password>(new Error("Password must have at least one special Caractere "));
            }


            return new Password(value);
        }

    }
}
