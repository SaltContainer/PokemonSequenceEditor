using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.OldSoundSetState)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.OldSoundSetState)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.OrionSoundSetState)]
    public class OrionSoundSetState : EditorSequenceFileCommand
    {
        public override string Name => "OrionSoundSetState";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("group")]
        [DefaultValue("")]
        [CommandParameterByteSize(128)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
		public string SoundGroup { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("name")]
        [DefaultValue("")]
        [CommandParameterByteSize(128)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public string SoundName { get; set; }

        public OrionSoundSetState(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
