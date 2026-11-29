using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestShowIntroductionMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestShowIntroductionMsg;
        public override string Name => "ContestShowIntroductionMsg";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("label")]
		public string Label { get; set; }
		[CommandValueName("index")]
		public int Index { get; set; }

        public ContestShowIntroductionMsg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Label = bdspCommand.Macro.GetValue("label")?.ParseString() ?? string.Empty;
            Index = bdspCommand.Macro.GetValue("index")?.ParseInt() ?? 0;
        }
    }
}
