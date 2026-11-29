using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraGroundCheckFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraGroundCheckFlg;
        public override string Name => "DprCameraGroundCheckFlg";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("height")]
		public float Height { get; set; }
		[CommandValueName("isFreeze")]
		public bool IsFreeze { get; set; }

        public DprCameraGroundCheckFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsEnable = values.GetValueOrDefault("isEnable")?.ParseBool() ?? false;
            Height = values.GetValueOrDefault("height")?.ParseFloat() ?? 0.1f;
            IsFreeze = values.GetValueOrDefault("isFreeze")?.ParseBool() ?? false;
        }
    }
}
