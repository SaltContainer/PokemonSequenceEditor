using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPlaySE : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPlaySE;
        public override string Name => "ContestPlaySE";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("seID")]
		public int SeID { get; set; }

        public ContestPlaySE(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            SeID = values.GetValueOrDefault("seID")?.ParseInt() ?? 0;
        }
    }
}
