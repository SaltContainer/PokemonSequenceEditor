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

        public EffLightShaftSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Intensity = bdspCommand.Macro.GetValue("intensity")?.ParseFloat() ?? 1.0f;
            LsColor = bdspCommand.Macro.GetValue("lsColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            SrcPos = bdspCommand.Macro.GetValue("srcPos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Length = bdspCommand.Macro.GetValue("length")?.ParseFloat() ?? 1.0f;
            GlareRatio = bdspCommand.Macro.GetValue("glareRatio")?.ParseFloat() ?? 0.25f;
            Attenuation = bdspCommand.Macro.GetValue("attenuation")?.ParseFloat() ?? 1.0f;
            NoiseMask = bdspCommand.Macro.GetValue("noiseMask")?.ParseFloat() ?? 1.0f;
            NoiseMaskFrequency = bdspCommand.Macro.GetValue("noiseMaskFrequency")?.ParseFloat() ?? 1.0f;
            RingIntensity = bdspCommand.Macro.GetValue("ringIntensity")?.ParseFloat() ?? 0.5f;
            RingOutClr = bdspCommand.Macro.GetValue("ringOutClr")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            RingRadius = bdspCommand.Macro.GetValue("ringRadius")?.ParseFloat() ?? 15.0f;
            RingAttenua = bdspCommand.Macro.GetValue("ringAttenua")?.ParseFloat() ?? 0.5f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}
