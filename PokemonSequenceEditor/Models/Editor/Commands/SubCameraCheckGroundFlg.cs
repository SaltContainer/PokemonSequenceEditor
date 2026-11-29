using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraCheckGroundFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraCheckGroundFlg;
        public override string Name => "SubCameraCheckGroundFlg";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("flg")]
		public bool Flg { get; set; }

        public SubCameraCheckGroundFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Flg = values.GetValueOrDefault("flg")?.ParseBool() ?? true;
        }
    }
}
