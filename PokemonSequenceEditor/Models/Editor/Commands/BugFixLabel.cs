using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.BugFixLabel)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.BugFixLabel)]
    public class BugFixLabel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BugFixLabel;
        public override string Name => "BugFixLabel";
        public override string Color => "Black";
        public override string Type => "";
        public override string PreFunc => "";


        public BugFixLabel(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
