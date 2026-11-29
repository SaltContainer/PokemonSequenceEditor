using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelParticle : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelParticle;
        public override string Name => "LabelParticle";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelParticle(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
