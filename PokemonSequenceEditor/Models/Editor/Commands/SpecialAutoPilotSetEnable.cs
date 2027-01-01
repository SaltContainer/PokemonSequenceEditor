using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.SpecialAutoPilotSetEnable)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.SpecialAutoPilotSetEnable)]
    public class SpecialAutoPilotSetEnable : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialAutoPilotSetEnable;
        public override string Name => "SpecialAutoPilotSetEnable";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("visible")]
        [DefaultValue(false)]
		public bool Visible { get; set; }

        public SpecialAutoPilotSetEnable(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
