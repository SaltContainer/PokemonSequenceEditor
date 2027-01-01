using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.LabelModel)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.LabelModel)]
    public class LabelModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelModel;
        public override string Name => "LabelModel";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelModel(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
