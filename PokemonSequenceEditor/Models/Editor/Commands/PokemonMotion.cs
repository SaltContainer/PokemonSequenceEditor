using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonMotion;
        public override string Name => "PokemonMotion";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("motion")]
		public SEQ_DEF_MOTION Motion { get; set; }

        public PokemonMotion(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Motion = (SEQ_DEF_MOTION?)bdspCommand.Macro.GetValue("motion")?.ParseInt() ?? 0;
        }
    }
}
