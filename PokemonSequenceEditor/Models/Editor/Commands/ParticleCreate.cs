using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleCreate;
        public override string Name => "ParticleCreate";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "PreloadParticle";

		[CommandValueName("file")]
		public string File { get; set; }
		[CommandValueName("isBallEffect")]
		public bool IsBallEffect { get; set; }
		[CommandValueName("isCapture")]
		public bool IsCapture { get; set; }
		[CommandValueName("isStreamLineEffect")]
		public bool IsStreamLineEffect { get; set; }
		[CommandValueName("isAttrEffect")]
		public bool IsAttrEffect { get; set; }
		[CommandValueName("index")]
		public int Index { get; set; }
		[CommandValueName("isMulti")]
		public bool IsMulti { get; set; }
		[CommandValueName("drawType")]
		public SEQ_DEF_EFF_DRAWTYPE DrawType { get; set; }
		[CommandValueName("rotOrder")]
		public SEQ_DEF_ROTATE_ORDER RotOrder { get; set; }
		[CommandValueName("forceCalc")]
		public int ForceCalc { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }
		[CommandValueName("deleteType")]
		public SEQ_DEF_PARTICLE_DELETE DeleteType { get; set; }

        public ParticleCreate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            File = values.GetValueOrDefault("file")?.ParseString() ?? string.Empty;
            IsBallEffect = values.GetValueOrDefault("isBallEffect")?.ParseBool() ?? false;
            IsCapture = values.GetValueOrDefault("isCapture")?.ParseBool() ?? false;
            IsStreamLineEffect = values.GetValueOrDefault("isStreamLineEffect")?.ParseBool() ?? false;
            IsAttrEffect = values.GetValueOrDefault("isAttrEffect")?.ParseBool() ?? false;
            Index = values.GetValueOrDefault("index")?.ParseInt() ?? -1;
            IsMulti = values.GetValueOrDefault("isMulti")?.ParseBool() ?? false;
            DrawType = (SEQ_DEF_EFF_DRAWTYPE?)values.GetValueOrDefault("drawType")?.ParseInt() ?? 0;
            RotOrder = (SEQ_DEF_ROTATE_ORDER?)values.GetValueOrDefault("rotOrder")?.ParseInt() ?? 0;
            ForceCalc = values.GetValueOrDefault("forceCalc")?.ParseInt() ?? -1;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
            DeleteType = (SEQ_DEF_PARTICLE_DELETE?)values.GetValueOrDefault("deleteType")?.ParseInt() ?? 0;
        }
    }
}
