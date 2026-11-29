using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelBelugaSound : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelBelugaSound;
        public override string Name => "LabelBelugaSound";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelBelugaSound(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
