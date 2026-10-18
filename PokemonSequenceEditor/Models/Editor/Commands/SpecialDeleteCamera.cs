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

		public string Envfile { get; set; }
		public string Motfile { get; set; }

        public SpecialDeleteCamera(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Envfile = bdspCommand.Macro.GetValue("envfile")?.ParseString() ?? string.Empty;
            Motfile = bdspCommand.Macro.GetValue("motfile")?.ParseString() ?? string.Empty;
        }
    }
}
