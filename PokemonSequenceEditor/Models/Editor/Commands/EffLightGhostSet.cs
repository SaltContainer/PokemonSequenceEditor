using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffLightGhostSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffLightGhostSet;
        public override string Name => "EffLightGhostSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("lumFactor")]
		public SEQ_DEF_LG_LUM LumFactor { get; set; }
		[CommandValueName("lightGhostShape")]
		public SEQ_DEF_LG_SHAPE LightGhostShape { get; set; }
		[CommandValueName("srcPos")]
		public Vector3 SrcPos { get; set; }
		[CommandValueName("lgColor")]
		public Vector3 LgColor { get; set; }
		[CommandValueName("intensity")]
		public float Intensity { get; set; }
		[CommandValueName("sizeScale")]
		public float SizeScale { get; set; }
		[CommandValueName("distScale")]
		public float DistScale { get; set; }
		[CommandValueName("vignette")]
		public float Vignette { get; set; }
		[CommandValueName("distortion")]
		public float Distortion { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffLightGhostSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            LumFactor = (SEQ_DEF_LG_LUM?)values.GetValueOrDefault("lumFactor")?.ParseInt() ?? 0;
            LightGhostShape = (SEQ_DEF_LG_SHAPE?)values.GetValueOrDefault("lightGhostShape")?.ParseInt() ?? 0;
            SrcPos = values.GetValueOrDefault("srcPos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            LgColor = values.GetValueOrDefault("lgColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Intensity = values.GetValueOrDefault("intensity")?.ParseFloat() ?? 1.0f;
            SizeScale = values.GetValueOrDefault("sizeScale")?.ParseFloat() ?? 1.0f;
            DistScale = values.GetValueOrDefault("distScale")?.ParseFloat() ?? 1.0f;
            Vignette = values.GetValueOrDefault("vignette")?.ParseFloat() ?? 1.0f;
            Distortion = values.GetValueOrDefault("distortion")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}
