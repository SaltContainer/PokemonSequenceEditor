using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffLensDistortionFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffLensDistortionFlg;
        public override string Name => "EffLensDistortionFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("enable")]
		public bool Enable { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffLensDistortionFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Enable = values.GetValueOrDefault("enable")?.ParseBool() ?? true;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}
