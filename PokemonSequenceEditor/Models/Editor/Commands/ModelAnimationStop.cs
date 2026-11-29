using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelAnimationStop : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelAnimationStop;
        public override string Name => "ModelAnimationStop";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("slot")]
		public int Slot { get; set; }

        public ModelAnimationStop(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Slot = bdspCommand.Macro.GetValue("slot")?.ParseInt() ?? 0;
        }
    }
}
