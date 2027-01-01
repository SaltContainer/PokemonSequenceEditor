using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Class)]
    public class ValidForFileTypeAttribute : Attribute
    {
        public SequenceFileType[] FileTypes { get; private set; }

        public ValidForFileTypeAttribute(SequenceFileType[] fileTypes)
        {
            FileTypes = fileTypes;
        }
    }
}
