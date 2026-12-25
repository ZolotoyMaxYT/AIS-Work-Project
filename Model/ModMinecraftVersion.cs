namespace Model
{
    public struct ModMinecraftVersion
    {
        public EntityVersion First;
        public EntityVersion Last;


        public ModMinecraftVersion(EntityVersion first, EntityVersion last)
        {
            First = first;
            Last = GetCorrectLastVersion(first, last);
        }
        public ModMinecraftVersion() : this(new(), new())
        {

        }

        public override string ToString()
        {
            return $"{First} - {Last}";
        }

        public static EntityVersion GetCorrectLastVersion(EntityVersion first, EntityVersion last)
        {
            return first.Type != last.Type ? new EntityVersion(first.Type, last.A, last.B, last.C) : last;
        }

        public bool IsCorrectFor(EntityVersion version)
        {
            return First <= version && Last >= version;
        }

        public static bool operator ==(ModMinecraftVersion x, ModMinecraftVersion y)
        {
            return x.First == y.First && x.Last == y.Last;
        }
        public static bool operator !=(ModMinecraftVersion x, ModMinecraftVersion y)
        {
            return x.First != y.First || x.Last != y.Last;
        }
        public override bool Equals(object? obj)
        {
            if (obj is not null && obj is ModMinecraftVersion vers) return this == vers;
            return false;
        }
        public override int GetHashCode()
        {
            return First.GetHashCode() + Last.GetHashCode();
        }
    }
}
