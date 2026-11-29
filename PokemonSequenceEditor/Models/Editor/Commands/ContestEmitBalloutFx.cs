using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestEmitBalloutFx : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestEmitBalloutFx;
        public override string Name => "ContestEmitBalloutFx";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("index")]
		public int Index { get; set; }

        public ContestEmitBalloutFx(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Index = bdspCommand.Macro.GetValue("index")?.ParseInt() ?? 0;
        }
    }
}
