using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraRotate;
        public override string Name => "DprCameraRotate";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("rot")]
		public Vector3 Rot { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("enableElemRot")]
		public bool[] EnableElemRot { get; set; }

        public DprCameraRotate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Rot = values.GetValueOrDefault("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
            EnableElemRot = values.GetValueOrDefault("enableElemRot")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
