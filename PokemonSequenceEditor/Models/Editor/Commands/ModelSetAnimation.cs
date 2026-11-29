using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetAnimation : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetAnimation;
        public override string Name => "ModelSetAnimation";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("file")]
		public string File { get; set; }
		[CommandValueName("loop")]
		public bool Loop { get; set; }
		[CommandValueName("slot")]
		public int Slot { get; set; }

        public ModelSetAnimation(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
            Loop = bdspCommand.Macro.GetValue("loop")?.ParseBool() ?? false;
            Slot = bdspCommand.Macro.GetValue("slot")?.ParseInt() ?? 0;
        }
    }
}
