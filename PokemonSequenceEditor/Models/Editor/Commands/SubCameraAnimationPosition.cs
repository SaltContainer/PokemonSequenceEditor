using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.SubCameraAnimationPosition)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.SubCameraAnimationPosition)]
    public class SubCameraAnimationPosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationPosition;
        public override string Name => "SubCameraAnimationPosition";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadCameraAnimation";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("camFile")]
        [DefaultValue("")]
		public string CamFileValue { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("anmFile")]
        [DefaultValue("")]
		public string AnmFile { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("pos")]
        [DefaultValue(new float[] {0.0f, 0.0f, 0.0f})]
		public Vector3 Pos { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("isFlip")]
        [DefaultValue(false)]
		public bool IsFlip { get; set; }

        public SubCameraAnimationPosition(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
