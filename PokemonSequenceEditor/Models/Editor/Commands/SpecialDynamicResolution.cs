using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.SpecialDynamicResolution)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.SpecialDynamicResolution)]
    public class SpecialDynamicResolution : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDynamicResolution;
        public override string Name => "SpecialDynamicResolution";
        public override string Color => "purple";
        public override string Type => string.Empty;
        public override string PreFunc => string.Empty;

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("enable")]
        [DefaultValue(true)]
		public bool Enable { get; set; }

        public SpecialDynamicResolution(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
