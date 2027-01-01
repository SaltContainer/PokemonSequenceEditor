using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.DprMessageDispTrainerTalk)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.DprMessageDispTrainerTalk)]
    public class DprMessageDispTrainerTalk : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprMessageDispTrainerTalk;
        public override string Name => "DprMessageDispTrainerTalk";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public DprMessageDispTrainerTalk(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
