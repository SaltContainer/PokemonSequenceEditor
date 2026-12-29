using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor
{
    public class EditorSequenceFileGroup
    {
        public string Name { get; set; }
        public int GrpNo { get; set; }
        public int IsOpen { get; set; }
        public int GrpDebug { get; set; }
        public byte BgColR { get; set; }
        public byte BgColG { get; set; }
        public byte BgColB { get; set; }

        public byte ColR { get; set; }
        public byte ColG { get; set; }
        public byte ColB { get; set; }
        public string GrpOption { get; set; }

        public List<EditorSequenceFileGroupOption> GroupOption { get; set; } = [];
        public List<EditorSequenceFileCommand> Commands { get; set; } = [];

        public int MinimumStartFrame => Commands.Min(c => c.StartFrame);
        public int MaximumEndFrame => Commands.Max(c => c.EndFrame);

        public int GetValueOfGroupOption(GRP_OPT opt)
        {
            return GroupOption.FirstOrDefault(o => o.Option == opt)?.Value ?? 0;
        }

        public void AddCommand(EditorSequenceFileCommand command)
        {
            command.Group = this;
            Commands.Add(command);
        }
    }
}
