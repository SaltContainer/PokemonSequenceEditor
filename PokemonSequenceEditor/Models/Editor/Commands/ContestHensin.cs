using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestHensin : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestHensin;
        public override string Name => "ContestHensin";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public ContestHensin(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
