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

        public SubCameraAnimationSpecialPos(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            CamFileValue = values.GetValueOrDefault("camFile")?.ParseString() ?? string.Empty;
            AnmFile = values.GetValueOrDefault("anmFile")?.ParseString() ?? string.Empty;
            PosTrg = (SEQ_DEF_SPPOS?)values.GetValueOrDefault("posTrg")?.ParseInt() ?? 0;
            PosOfs = values.GetValueOrDefault("posOfs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? true;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? true;
        }
    }
}
