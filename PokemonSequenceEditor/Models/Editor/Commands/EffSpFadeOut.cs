using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffSpFadeOut : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffSpFadeOut;
        public override string Name => "EffSpFadeOut";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("col")]
		public Vector3 Col { get; set; }
		[CommandValueName("alpha")]
		public float Alpha { get; set; }
		[CommandValueName("isCapthre")]
		public bool IsCapthre { get; set; }
		[CommandValueName("fadeType")]
		public FADE_TYPE FadeType { get; set; }
		[CommandValueName("isCpuBoost")]
		public bool IsCpuBoost { get; set; }

        public EffSpFadeOut(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Col = bdspCommand.Macro.GetValue("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Alpha = bdspCommand.Macro.GetValue("alpha")?.ParseFloat() ?? 255.0f;
            IsCapthre = bdspCommand.Macro.GetValue("isCapthre")?.ParseBool() ?? false;
            FadeType = (FADE_TYPE?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            IsCpuBoost = bdspCommand.Macro.GetValue("isCpuBoost")?.ParseBool() ?? false;
        }
    }
}
