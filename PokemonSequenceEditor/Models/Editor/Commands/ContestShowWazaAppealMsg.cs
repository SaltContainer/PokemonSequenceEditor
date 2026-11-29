using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestShowWazaAppealMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestShowWazaAppealMsg;
        public override string Name => "ContestShowWazaAppealMsg";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public ContestShowWazaAppealMsg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
