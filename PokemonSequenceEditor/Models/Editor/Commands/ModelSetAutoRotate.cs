using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetAutoRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetAutoRotate;
        public override string Name => "ModelSetAutoRotate";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }

        public ModelSetAutoRotate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
        }
    }
}
