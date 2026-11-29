using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonRotateSpecialPos : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonRotateSpecialPos;
        public override string Name => "PokemonRotateSpecialPos";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgPoke")]
		public SEQ_DEF_POS TrgPoke { get; set; }
		[CommandValueName("pos")]
		public SEQ_DEF_SPPOS Pos { get; set; }
		[CommandValueName("ofs")]
		public Vector3 Ofs { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("rotOfs")]
		public float RotOfs { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public PokemonRotateSpecialPos(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TrgPoke = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trgPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Pos = (SEQ_DEF_SPPOS?)bdspCommand.Macro.GetValue("pos")?.ParseInt() ?? 0;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            RotOfs = bdspCommand.Macro.GetValue("rotOfs")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
