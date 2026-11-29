using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationSpecialPos : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationSpecialPos;
        public override string Name => "SubCameraAnimationSpecialPos";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "PreloadCameraAnimation";

		[CommandValueName("camFileValue")]
		public string CamFileValue { get; set; }
		[CommandValueName("anmFile")]
		public string AnmFile { get; set; }
		[CommandValueName("posTrg")]
		public SEQ_DEF_SPPOS PosTrg { get; set; }
		[CommandValueName("posOfs")]
		public Vector3 PosOfs { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }

        public SubCameraAnimationSpecialPos(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            CamFileValue = bdspCommand.Macro.GetValue("camFile")?.ParseString() ?? string.Empty;
            AnmFile = bdspCommand.Macro.GetValue("anmFile")?.ParseString() ?? string.Empty;
            PosTrg = (SEQ_DEF_SPPOS?)bdspCommand.Macro.GetValue("posTrg")?.ParseInt() ?? 0;
            PosOfs = bdspCommand.Macro.GetValue("posOfs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
        }
    }
}
