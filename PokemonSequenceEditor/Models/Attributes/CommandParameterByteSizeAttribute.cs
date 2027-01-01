namespace PokemonSequenceEditor.Models.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CommandParameterByteSizeAttribute : Attribute
    {
        public int ByteSize { get; private set; }

        public CommandParameterByteSizeAttribute(int byteSize)
        {
            ByteSize = byteSize;
        }
    }
}
