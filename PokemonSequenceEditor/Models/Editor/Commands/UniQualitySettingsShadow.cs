using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class UniQualitySettingsShadow : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.UniQualitySettingsShadow;
        public override string Name => "UniQualitySettingsShadow";
        public override string Color => "violet";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isReset")]
		public bool IsReset { get; set; }
		[CommandValueName("shadowDistance")]
		public float ShadowDistance { get; set; }
		[CommandValueName("shadowNearPlaneOffset")]
		public float ShadowNearPlaneOffset { get; set; }

        public UniQualitySettingsShadow(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
            ShadowDistance = bdspCommand.Macro.GetValue("shadowDistance")?.ParseFloat() ?? 20.0f;
            ShadowNearPlaneOffset = bdspCommand.Macro.GetValue("shadowNearPlaneOffset")?.ParseFloat() ?? 3.0f;
        }
    }
}
