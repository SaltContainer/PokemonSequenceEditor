using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationTrainer;
        public override string Name => "SubCameraAnimationTrainer";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadCameraAnimationTrainer";

		[CommandValueName("camType")]
		public SEQ_DEF_TR_CAM CamType { get; set; }
		[CommandValueName("camFileValue")]
		public string CamFileValue { get; set; }
		[CommandValueName("anmFile")]
		public string AnmFile { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isScale")]
		public bool IsScale { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("isLoseCam")]
		public bool IsLoseCam { get; set; }

        public SubCameraAnimationTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            CamType = (SEQ_DEF_TR_CAM?)values.GetValueOrDefault("camType")?.ParseInt() ?? 0;
            CamFileValue = values.GetValueOrDefault("camFile")?.ParseString() ?? string.Empty;
            AnmFile = values.GetValueOrDefault("anmFile")?.ParseString() ?? string.Empty;
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Node = values.GetValueOrDefault("node")?.ParseString() ?? string.Empty;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? false;
            IsScale = values.GetValueOrDefault("isScale")?.ParseBool() ?? false;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? false;
            ForceUpdate = values.GetValueOrDefault("forceUpdate")?.ParseBool() ?? false;
            IsLoseCam = values.GetValueOrDefault("isLoseCam")?.ParseBool() ?? false;
        }
    }
}
