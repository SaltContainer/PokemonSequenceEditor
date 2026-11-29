using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffShadowBox : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffShadowBox;
        public override string Name => "EffShadowBox";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("minVec")]
		public Vector3 MinVec { get; set; }
		[CommandValueName("maxVec")]
		public Vector3 MaxVec { get; set; }
		[CommandValueName("rerative")]
		public bool Rerative { get; set; }

        public EffShadowBox(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MinVec = values.GetValueOrDefault("minVec")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            MaxVec = values.GetValueOrDefault("maxVec")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rerative = values.GetValueOrDefault("rerative")?.ParseBool() ?? true;
        }
    }
}
