using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialDeleteModelAnime : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDeleteModelAnime;
        public override string Name => "SpecialDeleteModelAnime";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("file")]
		public string File { get; set; }

        public SpecialDeleteModelAnime(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
        }
    }
}
