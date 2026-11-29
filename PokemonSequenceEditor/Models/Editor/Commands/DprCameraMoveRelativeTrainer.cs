using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraMoveRelativeTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraMoveRelativeTrainer;
        public override string Name => "DprCameraMoveRelativeTrainer";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgChara")]
		public SEQ_DEF_TRAINER TrgChara { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE_MODEL Node { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("trg")]
		public Vector3 Trg { get; set; }
		[CommandValueName("fov")]
		public float Fov { get; set; }
		[CommandValueName("rate")]
		public int Rate { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("enableElemPos")]
		public bool[] EnableElemPos { get; set; }
		[CommandValueName("enableElemTrg")]
		public bool[] EnableElemTrg { get; set; }

        public DprCameraMoveRelativeTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            TrgChara = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trgChara")?.ParseInt() ?? 0;
            Node = (SEQ_DEF_NODE_MODEL?)values.GetValueOrDefault("node")?.ParseInt() ?? (SEQ_DEF_NODE_MODEL)(-1);
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Trg = values.GetValueOrDefault("trg")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Fov = values.GetValueOrDefault("fov")?.ParseFloat() ?? 0.0f;
            Rate = values.GetValueOrDefault("rate")?.ParseInt() ?? 100;
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? true;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? true;
            ForceUpdate = values.GetValueOrDefault("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            EnableElemPos = values.GetValueOrDefault("enableElemPos")?.ParseBoolArray() ?? [true, true, true];
            EnableElemTrg = values.GetValueOrDefault("enableElemTrg")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
