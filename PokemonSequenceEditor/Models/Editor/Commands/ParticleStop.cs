using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleStop : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleStop;
        public override string Name => "ParticleStop";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public ParticleStop(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
