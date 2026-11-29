using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffDispBg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffDispBg;
        public override string Name => "EffDispBg";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isDisp")]
		public bool IsDisp { get; set; }
		[CommandValueName("maskLink")]
		public bool MaskLink { get; set; }

        public EffDispBg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsDisp = bdspCommand.Macro.GetValue("isDisp")?.ParseBool() ?? false;
            MaskLink = bdspCommand.Macro.GetValue("maskLink")?.ParseBool() ?? true;
        }
    }
}
