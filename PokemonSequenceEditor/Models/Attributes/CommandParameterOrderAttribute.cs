using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class CommandParameterOrderAttribute : Attribute
    {
        public SequenceFileType Type { get; private set; }
        public int Order { get; private set; }

        public CommandParameterOrderAttribute(SequenceFileType type, int order)
        {
            Type = type;
            Order = order;
        }
    }
}
