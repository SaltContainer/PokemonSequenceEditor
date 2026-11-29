using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraRotationFreeze : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraRotationFreeze;
        public override string Name => "DprCameraRotationFreeze";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("isUpdateRot")]
		public bool IsUpdateRot { get; set; }
		[CommandValueName("rot")]
		public Vector3 Rot { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }

        public DprCameraRotationFreeze(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsEnable = values.GetValueOrDefault("isEnable")?.ParseBool() ?? false;
            IsUpdateRot = values.GetValueOrDefault("isUpdateRot")?.ParseBool() ?? false;
            Rot = values.GetValueOrDefault("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
        }
    }
}
