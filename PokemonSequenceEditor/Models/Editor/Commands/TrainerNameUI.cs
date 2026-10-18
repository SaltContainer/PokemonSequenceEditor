using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerNameUI : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerNameUI;
        public override string Name => "TrainerNameUI";
        public override string Color => "lightblue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public bool Visible { get; set; }
		public int Value { get; set; }

        public TrainerNameUI(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? true;
            Value = bdspCommand.Macro.GetValue("value")?.ParseInt() ?? 0;
        }
    }
}
