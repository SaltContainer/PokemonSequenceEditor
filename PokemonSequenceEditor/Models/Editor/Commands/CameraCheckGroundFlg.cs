using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraCheckGroundFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraCheckGroundFlg;
        public override string Name => "CameraCheckGroundFlg";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("flg")]
		public bool Flg { get; set; }

        public CameraCheckGroundFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Flg = values.GetValueOrDefault("flg")?.ParseBool() ?? true;
        }
    }
}
