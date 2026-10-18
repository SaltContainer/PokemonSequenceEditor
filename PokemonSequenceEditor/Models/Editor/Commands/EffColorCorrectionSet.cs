using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffColorCorrectionSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffColorCorrectionSet;
        public override string Name => "EffColorCorrectionSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 ColorScale { get; set; }
		public Vector3 ColorBias { get; set; }
		public float Brightness { get; set; }
		public float Saturation { get; set; }
		public float Contrast { get; set; }
		public float Temperature { get; set; }
		public float SepiaTone { get; set; }
		public bool Inversion { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool SubCamera { get; set; }
		public bool IsReset { get; set; }

        public EffColorCorrectionSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            ColorScale = bdspCommand.Macro.GetValue("colorScale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            ColorBias = bdspCommand.Macro.GetValue("colorBias")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Brightness = bdspCommand.Macro.GetValue("brightness")?.ParseFloat() ?? 1.0f;
            Saturation = bdspCommand.Macro.GetValue("saturation")?.ParseFloat() ?? 1.0f;
            Contrast = bdspCommand.Macro.GetValue("contrast")?.ParseFloat() ?? 1.0f;
            Temperature = bdspCommand.Macro.GetValue("temperature")?.ParseFloat() ?? 6500.0f;
            SepiaTone = bdspCommand.Macro.GetValue("sepiaTone")?.ParseFloat() ?? 0.0f;
            Inversion = bdspCommand.Macro.GetValue("inversion")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
        }
    }
}
