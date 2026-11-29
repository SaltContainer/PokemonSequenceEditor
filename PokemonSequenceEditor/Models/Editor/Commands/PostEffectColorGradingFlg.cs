using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PostEffectColorGradingFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PostEffectColorGradingFlg;
        public override string Name => "PostEffectColorGradingFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }

        public PostEffectColorGradingFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsEnable = values.GetValueOrDefault("isEnable")?.ParseBool() ?? true;
        }
    }
}
