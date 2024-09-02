
using Domain.Primitives;
using FluentResults;

namespace Domain.ValueObjects
{
    public class RefreshTokenExpiry : ValueObject
    {
    
        
        public DateTime Value { get; }
        public RefreshTokenExpiry(DateTime value) 
        {
            Value= value;
        }

        public override IEnumerable<object> getAtomicValues()
        {
           yield  return Value;
        }

        private RefreshTokenExpiry()
        {
        }

        public static Result<RefreshTokenExpiry> Create(DateTime value)
        {
            if (value <= DateTime.UtcNow)
            {
                return Result.Fail<RefreshTokenExpiry>(new Error("RefreshTokenExpiry must be a future date"));
            }
            return new RefreshTokenExpiry(value);
        }

    }
}
