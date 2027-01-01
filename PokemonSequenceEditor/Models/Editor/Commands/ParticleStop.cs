using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.ParticleStop)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.ParticleStop)]
    public class ParticleStop : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleStop;
        public override string Name => "ParticleStop";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public ParticleStop(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
