using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PostEffectColorGradingSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PostEffectColorGradingSet;
        public override string Name => "PostEffectColorGradingSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("texture")]
		public string Texture { get; set; }
		[CommandValueName("influence")]
		public float Influence { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public PostEffectColorGradingSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Texture = values.GetValueOrDefault("texture")?.ParseString() ?? string.Empty;
            Influence = values.GetValueOrDefault("influence")?.ParseFloat() ?? 1.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
