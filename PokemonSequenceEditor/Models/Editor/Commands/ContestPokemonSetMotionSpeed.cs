using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonSetMotionSpeed : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonSetMotionSpeed;
        public override string Name => "ContestPokemonSetMotionSpeed";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("flg")]
		public bool Flg { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("speed")]
		public float Speed { get; set; }

        public ContestPokemonSetMotionSpeed(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Flg = bdspCommand.Macro.GetValue("flg")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Speed = bdspCommand.Macro.GetValue("speed")?.ParseFloat() ?? 0.0f;
        }
    }
}
