using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraMoveSpecialPos : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraMoveSpecialPos;
        public override string Name => "SubCameraMoveSpecialPos";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("posTrg")]
		public SEQ_DEF_SPPOS PosTrg { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("trg")]
		public Vector3 Trg { get; set; }
		[CommandValueName("fov")]
		public float Fov { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public SubCameraMoveSpecialPos(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            PosTrg = (SEQ_DEF_SPPOS?)bdspCommand.Macro.GetValue("posTrg")?.ParseInt() ?? 0;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Trg = bdspCommand.Macro.GetValue("trg")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Fov = bdspCommand.Macro.GetValue("fov")?.ParseFloat() ?? 0.0f;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
