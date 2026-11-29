using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundPokePinchFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundPokePinchFlg;
        public override string Name => "SoundPokePinchFlg";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isRTPC")]
		public bool IsRTPC { get; set; }
		[CommandValueName("isPlay")]
		public bool IsPlay { get; set; }

        public SoundPokePinchFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsRTPC = values.GetValueOrDefault("isRTPC")?.ParseBool() ?? true;
            IsPlay = values.GetValueOrDefault("isPlay")?.ParseBool() ?? true;
        }
    }
}
