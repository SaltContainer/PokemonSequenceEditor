using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonMotionStopResource : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonMotionStopResource;
        public override string Name => "PokemonMotionStopResource";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("slot")]
		public int Slot { get; set; }

        public PokemonMotionStopResource(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Slot = bdspCommand.Macro.GetValue("slot")?.ParseInt() ?? 0;
        }
    }
}
