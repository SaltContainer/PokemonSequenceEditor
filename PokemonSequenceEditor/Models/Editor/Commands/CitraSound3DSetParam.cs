using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.Sound3DSetParam)]
    public class CitraSound3DSetParam : EditorSequenceFileCommand
    {
        public override string Name => "CitraSound3DSetParam";
        public override string Color => "";
        public override string Type => "";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("priReduction")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public int PriReduction { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("panRange")]
        [DefaultValue(0.0f)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public float PanRange { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("sonic")]
        [DefaultValue(0.0f)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 2)]
        public float Sonic { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("param4")]
        [DefaultValue(0.0f)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 3)]
        public float Param4 { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("param5")]
        [DefaultValue(0.0f)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 4)]
        public float Param5 { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("unitDist")]
        [DefaultValue(0.0f)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 5)]
        public float UnitDist { get; set; }

        public CitraSound3DSetParam(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) { }
    }
}
