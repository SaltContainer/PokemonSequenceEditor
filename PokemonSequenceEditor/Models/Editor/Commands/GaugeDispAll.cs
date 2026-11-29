using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class GaugeDispAll : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.GaugeDispAll;
        public override string Name => "GaugeDispAll";
        public override string Color => "lightblue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public GaugeDispAll(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? true;
        }
    }
}
