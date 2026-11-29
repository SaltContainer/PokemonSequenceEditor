using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestShowOpeningMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestShowOpeningMsg;
        public override string Name => "ContestShowOpeningMsg";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public ContestShowOpeningMsg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
