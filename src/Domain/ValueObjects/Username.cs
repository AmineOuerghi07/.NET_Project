using Domain.Primitives;
using FluentResults;


namespace Domain.ValueObjects
{
    public sealed class Username : ValueObject
    {
        public string Value { get; }/*we are defining only the get because we want
                                      * the username object to be immutable by design
                                      * meaning one scean is istantiated we can not change
                                      * the value of the username 
                                      */
        private Username()
        {
            Value = string.Empty;
        }

        public override IEnumerable<object> getAtomicValues()
        {/* here we are going to return the values defining our Username ValueObject */
            yield return Value;/*for the definition of an iterator block and just return our 
                                username value 
                                */
        }
        /*to inforce a constraint for exmple for the lenght of the username is going to be 20 max*/
        public const int MAX_LENGHT = 25;
        private Username(string value)
        {

            Value = value;
        }
        public static Result<Username> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Fail<Username>(new Error("UserName.Empty "));
            }
            if (value.Length > MAX_LENGHT)
            {
                return Result.Fail<Username>(new Error("Username is too long "));
            }


            return new Username(value);
        }
        /* To use this Approche you can go now to your entity and implement the Username class so you can
         have the definition directly with your constraint that you need 
        and if you want to use it in your commande while creating a new user you just have to
        store the create mthode into a variable and use in the contractor the value of the variable
         */
    }
}
