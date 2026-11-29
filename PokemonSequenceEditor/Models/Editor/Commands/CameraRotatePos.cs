using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraRotatePos : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraRotatePos;
        public override string Name => "CameraRotatePos";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("angle")]
		public int Angle { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("flipTrg")]
		public SEQ_DEF_POS FlipTrg { get; set; }
		[CommandValueName("moveOpt")]
		public SEQ_DEF_MOVETYPE MoveOpt { get; set; }
		[CommandValueName("targetDist")]
		public float TargetDist { get; set; }

        public CameraRotatePos(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Angle = values.GetValueOrDefault("angle")?.ParseInt() ?? -1;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? false;
            FlipTrg = (SEQ_DEF_POS?)values.GetValueOrDefault("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            MoveOpt = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("moveOpt")?.ParseInt() ?? 0;
            TargetDist = values.GetValueOrDefault("targetDist")?.ParseFloat() ?? 0.0f;
        }
    }
}
