using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class BallBarDisp : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BallBarDisp;
        public override string Name => "BallBarDisp";
        public override string Color => "lightblue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

        [CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }

        public BallBarDisp(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
        }
    }
}
