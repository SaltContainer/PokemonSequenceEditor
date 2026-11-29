using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class RotomStartMessage : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.RotomStartMessage;
        public override string Name => "RotomStartMessage";
        public override string Color => "darkred";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("effType")]
		public ROTOM_EFFECT EffType { get; set; }
		[CommandValueName("opt")]
		public int Opt { get; set; }

        public RotomStartMessage(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            EffType = (ROTOM_EFFECT?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            Opt = values.GetValueOrDefault("opt")?.ParseInt() ?? -1;
        }
    }
}
