using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.ModelSetAnimationConfig)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.ModelSetAnimationConfig)]
    public class ModelSetAnimationConfig : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetAnimationConfig;
        public override string Name => "ModelSetAnimationConfig";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadModelAnimationConfig";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("file")]
        [DefaultValue("")]
		public string File { get; set; }

        public ModelSetAnimationConfig(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
