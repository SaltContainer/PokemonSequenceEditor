using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispCloudShadow : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispCloudShadow;
        public override string Name => "DispCloudShadow";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isDisp")]
		public bool IsDisp { get; set; }

        public DispCloudShadow(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsDisp = bdspCommand.Macro.GetValue("isDisp")?.ParseBool() ?? false;
        }
    }
}
