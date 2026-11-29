using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerMoveResetAll : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerMoveResetAll;
        public override string Name => "TrainerMoveResetAll";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("origin")]
		public bool Origin { get; set; }

        public TrainerMoveResetAll(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Origin = bdspCommand.Macro.GetValue("origin")?.ParseBool() ?? false;
        }
    }
}
