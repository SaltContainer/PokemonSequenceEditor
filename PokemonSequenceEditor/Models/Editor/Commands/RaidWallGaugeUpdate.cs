using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class RaidWallGaugeUpdate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.RaidWallGaugeUpdate;
        public override string Name => "RaidWallGaugeUpdate";
        public override string Color => "lightblue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("frame")]
		public int Frame { get; set; }

        public RaidWallGaugeUpdate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Frame = values.GetValueOrDefault("isEnable")?.ParseInt() ?? 0;
        }
    }
}
