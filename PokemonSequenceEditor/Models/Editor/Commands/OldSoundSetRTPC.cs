using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OldSoundSetRTPC : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OldSoundSetRTPC;
        public override string Name => "OldSoundSetRTPC";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("rtpc")]
		public string Rtpc { get; set; }
		[CommandValueName("value")]
		public float Value { get; set; }
		[CommandValueName("intr")]
		public int Intr { get; set; }

        public OldSoundSetRTPC(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Rtpc = bdspCommand.Macro.GetValue("rtpc")?.ParseString() ?? string.Empty;
            Value = bdspCommand.Macro.GetValue("value")?.ParseFloat() ?? 0.0f;
            Intr = bdspCommand.Macro.GetValue("intr")?.ParseInt() ?? 0;
        }
    }
}
