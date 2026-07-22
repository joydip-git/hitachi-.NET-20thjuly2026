using System.Reflection.Metadata.Ecma335;

namespace CollectionsDemo
{
    public class Person
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public override string ToString()
        {
            //return this.GetType().FullName;
            return $"{Id}, {Name}";
        }

        public override int GetHashCode()
        {
            const int seedValue = 31;
            int hash = this.Name.GetHashCode() * seedValue;
            hash = this.Id.GetHashCode() * hash;
            return hash;
        }

        public override bool Equals(object? obj)
        {
            //return base.Equals(obj);
            //return this == obj as Person;
            if (obj == null)
                throw new NullReferenceException("obj is null");
            if (obj is Person other)
            {
                if (!this.Id.Equals(other.Id))
                    return false;

                if (!this.Name.Equals(other.Name))
                    return false;

                return true;
            }
            else
                throw new ArgumentException($"obj is of type {obj.GetType().Name} and is not of type {nameof(Person)}");
        }
    }
}
