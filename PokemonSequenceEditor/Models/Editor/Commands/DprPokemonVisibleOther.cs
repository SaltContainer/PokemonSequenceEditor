using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonVisibleOther : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonVisibleOther;
        public override string Name => "DprPokemonVisibleOther";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public int Trg { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public DprPokemonVisibleOther(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? false;
        }
    }
}
