using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterScale;
        public override string Name => "ClusterScale";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("scale")]
		public Vector3 Scale { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }

        public ClusterScale(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Scale = values.GetValueOrDefault("scale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
        }
    }
}
