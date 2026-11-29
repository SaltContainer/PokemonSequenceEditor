using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispEffectSpEnvironmentLightDir : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispEffectSpEnvironmentLightDir;
        public override string Name => "DispEffectSpEnvironmentLightDir";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isReset")]
		public bool IsReset { get; set; }
		[CommandValueName("pitch")]
		public float Pitch { get; set; }
		[CommandValueName("yaw")]
		public float Yaw { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DispEffectSpEnvironmentLightDir(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsReset = values.GetValueOrDefault("isReset")?.ParseBool() ?? false;
            Pitch = values.GetValueOrDefault("pitch")?.ParseFloat() ?? 0.0f;
            Yaw = values.GetValueOrDefault("yaw")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
