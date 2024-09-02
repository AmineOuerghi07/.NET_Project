

using Domain.Primitives;
using FluentResults;

namespace Domain.ValueObjects
{
    public class MultiFactorAuthentifiacation : ValueObject
    {
        public override IEnumerable<object> getAtomicValues()
        {
            yield return IsEnabled;
        }

        public bool IsEnabled { get; }

        private MultiFactorAuthentifiacation()
        {
        }

        private MultiFactorAuthentifiacation(bool isEnabled)
        {
            IsEnabled = isEnabled;
        }

        public static Result<MultiFactorAuthentifiacation> Create(bool isEnabled)
        {
            return new MultiFactorAuthentifiacation(isEnabled);
        }

    }
}
