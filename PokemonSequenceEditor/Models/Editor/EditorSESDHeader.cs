using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor
{
    public class EditorSESDHeader
    {
        public SESDVersion Version { get; set; }
        public int NumberOfFrames { get; set; }
    }
}
