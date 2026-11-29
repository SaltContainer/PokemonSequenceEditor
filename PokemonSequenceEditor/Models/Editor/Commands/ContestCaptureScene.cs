using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestCaptureScene : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestCaptureScene;
        public override string Name => "ContestCaptureScene";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("capturePersent")]
		public int CapturePersent { get; set; }

        public ContestCaptureScene(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            CapturePersent = bdspCommand.Macro.GetValue("capturePersent")?.ParseInt() ?? 0;
        }
    }
}
