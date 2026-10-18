using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonSpMoveShake : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonSpMoveShake;
        public override string Name => "PokemonSpMoveShake";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public float Srate { get; set; }
		public float Erate { get; set; }
		public float Sdec { get; set; }
		public float Edec { get; set; }
		public SEQ_DEF_AXIS Axis { get; set; }
		public bool IsFlip { get; set; }

        public PokemonSpMoveShake(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Srate = bdspCommand.Macro.GetValue("srate")?.ParseFloat() ?? 0.0f;
            Erate = bdspCommand.Macro.GetValue("erate")?.ParseFloat() ?? 0.0f;
            Sdec = bdspCommand.Macro.GetValue("sdec")?.ParseFloat() ?? 0.0f;
            Edec = bdspCommand.Macro.GetValue("edec")?.ParseFloat() ?? 0.0f;
            Axis = (SEQ_DEF_AXIS?)bdspCommand.Macro.GetValue("axis")?.ParseInt() ?? 0;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? false;
        }
    }
}
