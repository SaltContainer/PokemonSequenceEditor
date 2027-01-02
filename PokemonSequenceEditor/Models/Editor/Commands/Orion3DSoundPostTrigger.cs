using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.Old3DSoundPostTrigger)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.Old3DSoundPostTrigger)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.Orion3DSoundPostTrigger)]
    public class Orion3DSoundPostTrigger : EditorSequenceFileCommand
    {
        public override string Name => "Orion3DSoundPostTrigger";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("trigger")]
        [DefaultValue("")]
        [CommandParameterByteSize(128)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public string Trigger { get; set; }

        public Orion3DSoundPostTrigger(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
