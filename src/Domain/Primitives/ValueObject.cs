

namespace Domain.Primitives
{
    /*
     In Domain Driven Desgin a valueObject is a type that is defined only by it s values
     if two value object have the same value they are concidered equal
     another important constraint for valueObject that they are immutable by design
     */
    public abstract class ValueObject : IEquatable<ValueObject>
    {
        /*
         * this abstract methode will be implemented by all the value objects inherting 
         * from  the value object base class and inside this method we will have to define 
         * what are the components that define this value object's sturctre 
         */
        public abstract IEnumerable<object> getAtomicValues();

        /*
         * ValuesAreEqual is a private method that takes another value object as
         * a parameter and compares the atomic values of the current object with
         * those of the other object.
           It uses the SequenceEqual method to check if the sequences returned by
           getAtomicValues are equal. SequenceEqual is a method provided by LINQ
           that checks if two sequences are equal by comparing their elements in order.

            IMPORTANT : those methodes are for enforcing our ValueObject to be equal 
         */
        private bool ValuesAreEqual(ValueObject other)
        {
            return getAtomicValues().SequenceEqual(other.getAtomicValues());
        }
        public override bool Equals(object? obj)
        {
            return obj is ValueObject other && ValuesAreEqual(other);
        }
        public override int GetHashCode()
        {
            return getAtomicValues().Aggregate(default(int),HashCode.Combine);
            /*Agregate method form LINQ return the final accumilated value */
        }

        public bool Equals(ValueObject? other)
        {
            return other is not null && ValuesAreEqual(other);
        }
        /*for the implementation of the ValueObject will be on the Folder named ValueObjects*/
    }
}
