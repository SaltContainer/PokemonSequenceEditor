using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialDeleteCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDeleteCamera;
        public override string Name => "SpecialDeleteCamera";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("envfile")]
		public string Envfile { get; set; }
		[CommandValueName("motfile")]
		public string Motfile { get; set; }

        public SpecialDeleteCamera(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Envfile = bdspCommand.Macro.GetValue("envfile")?.ParseString() ?? string.Empty;
            Motfile = bdspCommand.Macro.GetValue("motfile")?.ParseString() ?? string.Empty;
        }
    }
}
