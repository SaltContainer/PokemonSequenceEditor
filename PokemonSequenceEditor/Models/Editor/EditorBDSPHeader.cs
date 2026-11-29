using PokemonSequenceEditor.Models.Unity;

namespace PokemonSequenceEditor.Models.Editor
{
    public class EditorBDSPHeader
    {
        public UnityFileReference GameObject { get; set; }
        public int Enabled { get; set; }
        public UnityFileReference Script { get; set; }
        public string Name { get; set; }
    }
}
