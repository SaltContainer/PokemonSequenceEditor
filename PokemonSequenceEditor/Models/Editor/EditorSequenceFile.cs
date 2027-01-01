namespace PokemonSequenceEditor.Models.Editor
{
    public class EditorSequenceFile
    {
        public List<EditorSequenceFileGroup> Groups { get; set; } = [];
        public List<EditorSequenceFileCommand> Commands { get; set; } = [];

        public EditorBDSPHeader BDSPHeader { get; set; }
        public EditorSESDHeader SESDHeader { get; set; }
    }
}
