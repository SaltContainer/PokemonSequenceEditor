using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.Old3DSoundMoveRelativePoke)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.Old3DSoundMoveRelativePoke)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.Orion3DSoundMoveRelativePoke)]
    public class Orion3DSoundMoveRelativePoke : EditorSequenceFileCommand
    {
        public override string Name => "Orion3DSoundMoveRelativePoke";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("trg")]
        [DefaultValue(SEQ_DEF_POS.SEQ_DEF_POS_DEF)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public SEQ_DEF_POS Trg { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("node")]
        [DefaultValue(0)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public SEQ_DEF_NODE Node { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("pos")]
        [DefaultValue(new float[] {0.0f, 0.0f, 0.0f})]
        [CommandParameterByteSize(12)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 2)]
        public Vector3 Pos { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("rate")]
        [DefaultValue(100)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 3)]
        public int Rate { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("isFlip")]
        [DefaultValue(true)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 4)]
        public bool IsFlip { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("isScale")]
        [DefaultValue(true)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 5)]
        public bool IsScale { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("isRot")]
        [DefaultValue(true)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 6)]
        public bool IsRot { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("isRotPos")]
        [DefaultValue(true)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 7)]
        public bool IsRotPos { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("forceUpdate")]
        [DefaultValue(false)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 8)]
        public bool ForceUpdate { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("move")]
        [DefaultValue(0)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 9)]
        public SEQ_DEF_MOVETYPE Move { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("enableElem")]
        [DefaultValue(new bool[] {true, true, true})]
        [CommandParameterByteSize(12)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 10)]
        public bool[] EnableElem { get; set; }

        public Orion3DSoundMoveRelativePoke(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
