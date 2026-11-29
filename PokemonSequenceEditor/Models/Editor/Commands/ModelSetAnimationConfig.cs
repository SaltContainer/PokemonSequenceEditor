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

        public ModelSetAnimationConfig(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
        }
    }
}
