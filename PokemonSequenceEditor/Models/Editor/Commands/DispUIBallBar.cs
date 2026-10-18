using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispUIBallBar : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispUIBallBar;
        public override string Name => "DispUIBallBar";
        public override string Color => "lightblue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public bool IsDisp { get; set; }

        public DispUIBallBar(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            IsDisp = bdspCommand.Macro.GetValue("isDisp")?.ParseBool() ?? false;
        }
    }
}
