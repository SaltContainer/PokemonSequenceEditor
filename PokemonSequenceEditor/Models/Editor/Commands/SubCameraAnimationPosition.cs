using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationPosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationPosition;
        public override string Name => "SubCameraAnimationPosition";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadCameraAnimation";

		[CommandValueName("camFileValue")]
		public string CamFileValue { get; set; }
		[CommandValueName("anmFile")]
		public string AnmFile { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }

        public SubCameraAnimationPosition(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            CamFileValue = values.GetValueOrDefault("camFile")?.ParseString() ?? string.Empty;
            AnmFile = values.GetValueOrDefault("anmFile")?.ParseString() ?? string.Empty;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? false;
        }
    }
}
