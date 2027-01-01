using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.SpecialDeleteCamera)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.SpecialDeleteCamera)]
    public class SpecialDeleteCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDeleteCamera;
        public override string Name => "SpecialDeleteCamera";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("envfile")]
        [DefaultValue("")]
		public string Envfile { get; set; }
        
		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("motfile")]
        [DefaultValue("")]
		public string Motfile { get; set; }

        public SpecialDeleteCamera(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
