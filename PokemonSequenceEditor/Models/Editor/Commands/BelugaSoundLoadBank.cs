using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class BelugaSoundLoadBank : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BelugaSoundLoadBank;
        public override string Name => "BelugaSoundLoadBank";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("bankName")]
		public string BankName { get; set; }

        public BelugaSoundLoadBank(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            BankName = bdspCommand.Macro.GetValue("name")?.ParseString() ?? string.Empty;
        }
    }
}
