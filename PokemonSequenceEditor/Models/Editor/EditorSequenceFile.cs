
namespace PokemonSequenceEditor.Models.Editor
{
    public class EditorSequenceFile
    {
        public List<EditorSequenceFileGroup> Groups { get; set; } = new List<EditorSequenceFileGroup>();
        public List<EditorSequenceFileCommand> Commands { get; set; } = new List<EditorSequenceFileCommand>();
    }
}
