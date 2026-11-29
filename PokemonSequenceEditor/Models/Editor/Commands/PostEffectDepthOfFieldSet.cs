using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PostEffectDepthOfFieldSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PostEffectDepthOfFieldSet;
        public override string Name => "PostEffectDepthOfFieldSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("farDepth")]
		public float FarDepth { get; set; }
		[CommandValueName("focalLength")]
		public float FocalLength { get; set; }
		[CommandValueName("distance")]
		public float Distance { get; set; }
		[CommandValueName("blurry")]
		public float Blurry { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("isReset")]
		public bool IsReset { get; set; }

        public PostEffectDepthOfFieldSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            FarDepth = values.GetValueOrDefault("farDepth")?.ParseFloat() ?? 30.0f;
            FocalLength = values.GetValueOrDefault("focalLength")?.ParseFloat() ?? 5.0f;
            Distance = values.GetValueOrDefault("distance")?.ParseFloat() ?? 0.0f;
            Blurry = values.GetValueOrDefault("blurry")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            IsReset = values.GetValueOrDefault("isReset")?.ParseBool() ?? false;
        }
    }
}
