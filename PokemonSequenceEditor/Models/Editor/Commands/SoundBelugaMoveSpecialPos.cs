using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundBelugaMoveSpecialPos : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundBelugaMoveSpecialPos;
        public override string Name => "SoundBelugaMoveSpecialPos";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_SPPOS Pos { get; set; }
		public Vector3 Ofs { get; set; }
		public bool IsFlip { get; set; }
		public bool IsRot { get; set; }

        public SoundBelugaMoveSpecialPos(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = (SEQ_DEF_SPPOS?)bdspCommand.Macro.GetValue("pos")?.ParseInt() ?? 0;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
        }
    }
}
