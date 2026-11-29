using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprTrainerMoveResetAll : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprTrainerMoveResetAll;
        public override string Name => "DprTrainerMoveResetAll";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("place")]
		public SEQ_DEF_DEFAULT_PLACEMENT Place { get; set; }

        public DprTrainerMoveResetAll(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Place = (SEQ_DEF_DEFAULT_PLACEMENT?)values.GetValueOrDefault("place")?.ParseInt() ?? 0;
        }
    }
}
