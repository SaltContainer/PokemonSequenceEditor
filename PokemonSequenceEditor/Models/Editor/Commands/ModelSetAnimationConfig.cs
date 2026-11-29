using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetAnimationConfig : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetAnimationConfig;
        public override string Name => "ModelSetAnimationConfig";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadModelAnimationConfig";

		[CommandValueName("file")]
		public string File { get; set; }

        public ModelSetAnimationConfig(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            File = values.GetValueOrDefault("file")?.ParseString() ?? string.Empty;
        }
    }
}
