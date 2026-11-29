using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestEmitBalloutFx : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestEmitBalloutFx;
        public override string Name => "ContestEmitBalloutFx";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("index")]
		public int Index { get; set; }

        public ContestEmitBalloutFx(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Index = values.GetValueOrDefault("index")?.ParseInt() ?? 0;
        }
    }
}
