using Domain.Enum;
using Domain.Primitives;
using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{
    public sealed class Status : ValueObject
    {
        public override IEnumerable<object> getAtomicValues()
        {
            yield return Value;
        }

        private Status()
        {
        }

        public UserStatus Value { get; }

        private Status(UserStatus value)
        {
            Value = value;  
        }
        public static Result<Status> Create(UserStatus value)
        {

            return new Status(value);
        }
    }
}
