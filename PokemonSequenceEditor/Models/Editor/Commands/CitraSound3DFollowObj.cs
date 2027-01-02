using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.Sound3DFollowObj)]
    public class CitraSound3DFollowObj : EditorSequenceFileCommand
    {
        public override string Name => "CitraSound3DFollowObj";
        public override string Color => "";
        public override string Type => "";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("type")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public int FollowType { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("trg")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public int Trg { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("ofs")]
        [DefaultValue(new float[] { 0.0f, 0.0f, 0.0f })]
        [CommandParameterByteSize(12)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 2)]
        public Vector3 Ofs { get; set; }

        public CitraSound3DFollowObj(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) { }
    }
}
