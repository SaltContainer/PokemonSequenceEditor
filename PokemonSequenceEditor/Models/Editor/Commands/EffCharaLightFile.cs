using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffCharaLightFile : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffCharaLightFile;
        public override string Name => "EffCharaLightFile";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("envfile")]
		public string Envfile { get; set; }
		[CommandValueName("enable")]
		public bool Enable { get; set; }

        public EffCharaLightFile(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Envfile = bdspCommand.Macro.GetValue("envfile")?.ParseString() ?? string.Empty;
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? true;
        }
    }
}
