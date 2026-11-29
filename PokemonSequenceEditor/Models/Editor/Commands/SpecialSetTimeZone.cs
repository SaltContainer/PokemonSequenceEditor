using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialSetTimeZone : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialSetTimeZone;
        public override string Name => "SpecialSetTimeZone";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("timeZone")]
		public SEQ_DEF_TIME_ZONE TimeZone { get; set; }

        public SpecialSetTimeZone(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TimeZone = (SEQ_DEF_TIME_ZONE?)bdspCommand.Macro.GetValue("timeZone")?.ParseInt() ?? 0;
        }
    }
}
