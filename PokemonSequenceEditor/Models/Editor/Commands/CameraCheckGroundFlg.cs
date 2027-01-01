using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.CameraCheckGroundFlg)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.CameraCheckGroundFlg)]
    public class CameraCheckGroundFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraCheckGroundFlg;
        public override string Name => "CameraCheckGroundFlg";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("flg")]
        [DefaultValue(true)]
		public bool Flg { get; set; }

        public CameraCheckGroundFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
