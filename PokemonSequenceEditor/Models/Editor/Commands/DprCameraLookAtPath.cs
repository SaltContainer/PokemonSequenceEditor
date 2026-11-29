using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraLookAtPath : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraLookAtPath;
        public override string Name => "DprCameraLookAtPath";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("pathType")]
		public SEQ_DEF_PATHTYPE PathType { get; set; }
		[CommandValueName("p0")]
		public Vector3 P0 { get; set; }
		[CommandValueName("p1")]
		public Vector3 P1 { get; set; }
		[CommandValueName("p2")]
		public Vector3 P2 { get; set; }
		[CommandValueName("p3")]
		public Vector3 P3 { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("enableElem")]
		public bool[] EnableElem { get; set; }

        public DprCameraLookAtPath(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
            PathType = (SEQ_DEF_PATHTYPE?)values.GetValueOrDefault("pathType")?.ParseInt() ?? (SEQ_DEF_PATHTYPE)(-1);
            P0 = values.GetValueOrDefault("p0")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            P1 = values.GetValueOrDefault("p1")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            P2 = values.GetValueOrDefault("p2")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            P3 = values.GetValueOrDefault("p3")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            EnableElem = values.GetValueOrDefault("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
