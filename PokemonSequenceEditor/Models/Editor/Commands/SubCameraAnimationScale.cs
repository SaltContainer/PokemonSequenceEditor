using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationScale;
        public override string Name => "SubCameraAnimationScale";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }

        public SubCameraAnimationScale(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
        }
    }
}
