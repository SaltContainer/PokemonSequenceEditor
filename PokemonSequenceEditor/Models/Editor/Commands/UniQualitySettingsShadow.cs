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

        public UniQualitySettingsShadow(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsReset = values.GetValueOrDefault("isReset")?.ParseBool() ?? false;
            ShadowDistance = values.GetValueOrDefault("shadowDistance")?.ParseFloat() ?? 20.0f;
            ShadowNearPlaneOffset = values.GetValueOrDefault("shadowNearPlaneOffset")?.ParseFloat() ?? 3.0f;
        }
    }
}
