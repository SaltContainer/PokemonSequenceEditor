using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonVisibleAll : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonVisibleAll;
        public override string Name => "PokemonVisibleAll";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public PokemonVisibleAll(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? false;
        }
    }
}
