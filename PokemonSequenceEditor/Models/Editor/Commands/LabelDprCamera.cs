using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.LabelDprCamera)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.LabelDprCamera)]
    public class LabelDprCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDprCamera;
        public override string Name => "LabelDprCamera";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDprCamera(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
