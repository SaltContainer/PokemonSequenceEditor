using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelVibration : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelVibration;
        public override string Name => "LabelVibration";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelVibration(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
