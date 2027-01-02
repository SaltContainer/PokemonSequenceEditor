using System.Reflection;

namespace PokemonSequenceEditor.Models.Editor
{
    public class EditorParameterMetadata
    {
        public string ParameterName { get; set; }
        public PropertyInfo Property { get; set; }
        public int ByteSize { get; set; }
        public int Order { get; set; }
        public object DefaultValue { get; set; }
    }
}
