using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.MessageWazaStart)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.MessageWazaStart)]
    public class MessageWazaStart : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.MessageWazaStart;
        public override string Name => "MessageWazaStart";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public MessageWazaStart(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
