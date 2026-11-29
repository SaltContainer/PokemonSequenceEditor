using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestShowMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestShowMsg;
        public override string Name => "ContestShowMsg";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("label")]
		public string Label { get; set; }

        public ContestShowMsg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Label = bdspCommand.Macro.GetValue("label")?.ParseString() ?? string.Empty;
        }
    }
}
