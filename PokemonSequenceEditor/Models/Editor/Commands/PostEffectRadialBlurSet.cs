using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PostEffectRadialBlurSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PostEffectRadialBlurSet;
        public override string Name => "PostEffectRadialBlurSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("center")]
		public Vector3 Center { get; set; }
		[CommandValueName("intensity")]
		public float Intensity { get; set; }
		[CommandValueName("numSamples")]
		public int NumSamples { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public PostEffectRadialBlurSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Center = values.GetValueOrDefault("center")?.ParseVector3() ?? new Vector3(0.5f, 0.5f, 0.0f);
            Intensity = values.GetValueOrDefault("intensity")?.ParseFloat() ?? 0.0f;
            NumSamples = values.GetValueOrDefault("numSamples")?.ParseInt() ?? 3;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
