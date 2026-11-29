using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleMoveSpecialPos : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleMoveSpecialPos;
        public override string Name => "ParticleMoveSpecialPos";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("pos")]
		public SEQ_DEF_SPPOS Pos { get; set; }
		[CommandValueName("ofs")]
		public Vector3 Ofs { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleMoveSpecialPos(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = (SEQ_DEF_SPPOS?)bdspCommand.Macro.GetValue("pos")?.ParseInt() ?? 0;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
