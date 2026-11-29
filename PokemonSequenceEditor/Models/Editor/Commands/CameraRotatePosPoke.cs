using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraRotatePosPoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraRotatePosPoke;
        public override string Name => "CameraRotatePosPoke";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("posTrg")]
		public SEQ_DEF_POS PosTrg { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public CameraRotatePosPoke(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            PosTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("posTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
