using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffSpFadeIn : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffSpFadeIn;
        public override string Name => "EffSpFadeIn";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("col")]
		public Vector3 Col { get; set; }
		[CommandValueName("alpha")]
		public float Alpha { get; set; }
		[CommandValueName("fadeType")]
		public FADE_TYPE FadeType { get; set; }

        public EffSpFadeIn(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Col = values.GetValueOrDefault("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Alpha = values.GetValueOrDefault("alpha")?.ParseFloat() ?? 255.0f;
            FadeType = (FADE_TYPE?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
        }
    }
}
