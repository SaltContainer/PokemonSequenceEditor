using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialDeleteModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDeleteModel;
        public override string Name => "SpecialDeleteModel";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public string File { get; set; }

        public SpecialDeleteModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
        }
    }
}
