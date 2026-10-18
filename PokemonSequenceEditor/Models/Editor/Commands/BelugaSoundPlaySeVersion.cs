using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class BelugaSoundPlaySeVersion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BelugaSoundPlaySeVersion;
        public override string Name => "BelugaSoundPlaySeVersion";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public string PikaEvent { get; set; }
		public string EeveEvent { get; set; }
		public bool Is3d { get; set; }

        public BelugaSoundPlaySeVersion(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            PikaEvent = bdspCommand.Macro.GetValue("pikaEvent")?.ParseString() ?? string.Empty;
            EeveEvent = bdspCommand.Macro.GetValue("eeveEvent")?.ParseString() ?? string.Empty;
            Is3d = bdspCommand.Macro.GetValue("is3d")?.ParseBool() ?? true;
        }
    }
}
