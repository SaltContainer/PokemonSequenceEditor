using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.SpecialDeleteParticle)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.SpecialDeleteParticle)]
    public class SpecialDeleteParticle : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDeleteParticle;
        public override string Name => "SpecialDeleteParticle";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("file")]
        [DefaultValue("")]
		public string File { get; set; }

        public SpecialDeleteParticle(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
