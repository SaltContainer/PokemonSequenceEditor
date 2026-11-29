using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestCloseMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestCloseMsg;
        public override string Name => "ContestCloseMsg";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public ContestCloseMsg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
