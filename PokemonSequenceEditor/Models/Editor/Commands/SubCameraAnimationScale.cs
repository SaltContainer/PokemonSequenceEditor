using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.SubCameraAnimationScale)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.SubCameraAnimationScale)]
    public class SubCameraAnimationScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationScale;
        public override string Name => "SubCameraAnimationScale";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("pos")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 Pos { get; set; }

        public SubCameraAnimationScale(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
