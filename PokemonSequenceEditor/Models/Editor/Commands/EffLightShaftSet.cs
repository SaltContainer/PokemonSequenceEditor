using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffLightShaftSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffLightShaftSet;
        public override string Name => "EffLightShaftSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("intensity")]
		public float Intensity { get; set; }
		[CommandValueName("lsColor")]
		public Vector3 LsColor { get; set; }
		[CommandValueName("srcPos")]
		public Vector3 SrcPos { get; set; }
		[CommandValueName("length")]
		public float Length { get; set; }
		[CommandValueName("glareRatio")]
		public float GlareRatio { get; set; }
		[CommandValueName("attenuation")]
		public float Attenuation { get; set; }
		[CommandValueName("noiseMask")]
		public float NoiseMask { get; set; }
		[CommandValueName("noiseMaskFrequency")]
		public float NoiseMaskFrequency { get; set; }
		[CommandValueName("ringIntensity")]
		public float RingIntensity { get; set; }
		[CommandValueName("ringOutClr")]
		public Vector3 RingOutClr { get; set; }
		[CommandValueName("ringRadius")]
		public float RingRadius { get; set; }
		[CommandValueName("ringAttenua")]
		public float RingAttenua { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffLightShaftSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Intensity = values.GetValueOrDefault("intensity")?.ParseFloat() ?? 1.0f;
            LsColor = values.GetValueOrDefault("lsColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            SrcPos = values.GetValueOrDefault("srcPos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Length = values.GetValueOrDefault("length")?.ParseFloat() ?? 1.0f;
            GlareRatio = values.GetValueOrDefault("glareRatio")?.ParseFloat() ?? 0.25f;
            Attenuation = values.GetValueOrDefault("attenuation")?.ParseFloat() ?? 1.0f;
            NoiseMask = values.GetValueOrDefault("noiseMask")?.ParseFloat() ?? 1.0f;
            NoiseMaskFrequency = values.GetValueOrDefault("noiseMaskFrequency")?.ParseFloat() ?? 1.0f;
            RingIntensity = values.GetValueOrDefault("ringIntensity")?.ParseFloat() ?? 0.5f;
            RingOutClr = values.GetValueOrDefault("ringOutClr")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            RingRadius = values.GetValueOrDefault("ringRadius")?.ParseFloat() ?? 15.0f;
            RingAttenua = values.GetValueOrDefault("ringAttenua")?.ParseFloat() ?? 0.5f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}
