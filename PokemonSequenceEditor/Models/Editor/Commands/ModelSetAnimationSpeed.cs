using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetAnimationSpeed : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetAnimationSpeed;
        public override string Name => "ModelSetAnimationSpeed";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("speed")]
		public float Speed { get; set; }
		[CommandValueName("slot")]
		public int Slot { get; set; }

        public ModelSetAnimationSpeed(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Speed = bdspCommand.Macro.GetValue("speed")?.ParseFloat() ?? 0.0f;
            Slot = bdspCommand.Macro.GetValue("slot")?.ParseInt() ?? 0;
        }
    }
}
