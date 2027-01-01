using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class CommandMetadataAttribute : Attribute
    {
        public SequenceFileType Type { get; private set; }
        public long ID { get; private set; }

        public CommandMetadataAttribute(SequenceFileType type, long id)
        {
            Type = type;
            ID = id;
        }
    }
}
