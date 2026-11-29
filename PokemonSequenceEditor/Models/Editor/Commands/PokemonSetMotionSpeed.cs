using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonSetMotionSpeed : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonSetMotionSpeed;
        public override string Name => "PokemonSetMotionSpeed";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("flg")]
		public bool Flg { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("speed")]
		public float Speed { get; set; }

        public PokemonSetMotionSpeed(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Flg = bdspCommand.Macro.GetValue("flg")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Speed = bdspCommand.Macro.GetValue("speed")?.ParseFloat() ?? 0.0f;
        }
    }
}
