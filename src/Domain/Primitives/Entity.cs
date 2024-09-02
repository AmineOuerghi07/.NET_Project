namespace Domain.Primitives
{
    /*
     * this class is abstract so no one can create an instance of this class
     * so i can create a class inherting from the Entity
     * once an entity is created and it has an id assigned to it it can not be
     * changed throwout the lifeTime of the entity exitance and the keyWord Init granties
     * this constraint and we make it private so we can set it from inside the entity class
     */
    public abstract class Entity : IEquatable<Entity>
    {
        /*
         The IEquatable<T> interface is used by generic collection objects such
         as Dictionary<TKey,TValue>, List<T>, and LinkedList<T> when testing for 
         equality in such methods as Contains, IndexOf, LastIndexOf, and Remove.
         It should be implemented for any object that might be stored in a generic
         collection.
         */

        protected Entity(Guid id)
        {
            Id = id;    
        }
        public Guid Id { get; private init; }
        /*
          The Domain Driven Desgin Concept in the entity is that an entity is defined by it s 
           identity so for two enitites concidered equal they need to have the same id which is 
           logic so to support that we are going to add two additional methods in this class 
           which are the Equals method and getHashCode which is useful when we are creating a
            collection of entite types 
         */
        public override bool Equals(object? obj)
        {
            if(obj == null) return false;
            if(obj.GetType() != GetType()) return false;
            if(obj is not Entity entity ) return false;
            return entity.Id == Id;

        }
        public override int GetHashCode()
        {
            return Id.GetHashCode()* 56;
        }
        public bool Equals(Entity? other)
        {
            if(other is null) return false;
            if(other.GetType() != GetType()) return false;
            return other.Id == Id;
        }
        /*
         * here we are implementing the static oporetor equal == and not equals !=
         */
        public static bool operator==(Entity? first, Entity? second)
        {
            return first is not null && second is not null && first.Equals(second);
        }
        public static bool operator !=(Entity? first, Entity? second)
        {
            return !(first == second);
        }
    }

}
