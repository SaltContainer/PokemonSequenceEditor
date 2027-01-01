using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor
{
    public class EditorCommandMetadata
    {
        public SequenceFileType Type { get; set; }
        public long CommandID { get; set; }
        public List<EditorParameterMetadata> Parameters { get; set; }
    }
}
