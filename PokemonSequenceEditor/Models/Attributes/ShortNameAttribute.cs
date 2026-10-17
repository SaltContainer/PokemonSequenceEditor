namespace PokemonSequenceEditor.Models.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ShortNameAttribute : Attribute
    {
        public string ShortName { get; private set; }

        public ShortNameAttribute(string shortName)
        {
            ShortName = shortName;
        }
    }
}
