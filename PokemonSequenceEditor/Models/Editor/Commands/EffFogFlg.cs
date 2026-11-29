using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFogFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFogFlg;
        public override string Name => "EffFogFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("visible")]
		public bool Visible { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }
		[CommandValueName("isReset")]
		public bool IsReset { get; set; }

        public EffFogFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Visible = values.GetValueOrDefault("visible")?.ParseBool() ?? true;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
            IsReset = values.GetValueOrDefault("isReset")?.ParseBool() ?? false;
        }
    }
}
