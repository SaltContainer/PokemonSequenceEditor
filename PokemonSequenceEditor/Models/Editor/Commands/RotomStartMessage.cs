using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class RotomStartMessage : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.RotomStartMessage;
        public override string Name => "RotomStartMessage";
        public override string Color => "darkred";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("effType")]
		public ROTOM_EFFECT EffType { get; set; }
		[CommandValueName("opt")]
		public int Opt { get; set; }

        public RotomStartMessage(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            EffType = (ROTOM_EFFECT?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            Opt = bdspCommand.Macro.GetValue("opt")?.ParseInt() ?? -1;
        }
    }
}
