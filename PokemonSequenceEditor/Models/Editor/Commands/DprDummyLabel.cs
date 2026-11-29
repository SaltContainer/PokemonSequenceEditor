using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprDummyLabel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprDummyLabel;
        public override string Name => "DprDummyLabel";
        public override string Color => "white";
        public override string Type => "";
        public override string PreFunc => "";


        public DprDummyLabel(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
