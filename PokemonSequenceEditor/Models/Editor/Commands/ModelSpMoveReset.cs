using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.ModelSpMoveReset)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.ModelSpMoveReset)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.ModelSpMoveReset)]
    public class ModelSpMoveReset : EditorSequenceFileCommand
    {
        public override BDSPCommandNo CommandNo => BDSPCommandNo.ModelSpMoveReset;
        public override string Name => "ModelSpMoveReset";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";


        public ModelSpMoveReset(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
