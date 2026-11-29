namespace PokemonSequenceEditor.Models.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CommandValueNameAttribute : Attribute
    {
        public string Name { get; private set; }

        public CommandValueNameAttribute(string name)
        {
            Name = name;
        }
    }
}
