
using Domain.Primitives;
using FluentResults;

namespace Domain.ValueObjects
{
    public sealed class Email : ValueObject
    {

        public string Value { get; }



        public override IEnumerable<object> getAtomicValues()
        {
            yield return Value;
        }



        private Email () {
            Value = string.Empty;
        } 
        private Email(string value)
        {

            Value = value;
        }
        public static Result<Email> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Fail<Email>(new Error("Email value cannot be null or empty"));
            }

            return new Email(value);
        }
    }
}
