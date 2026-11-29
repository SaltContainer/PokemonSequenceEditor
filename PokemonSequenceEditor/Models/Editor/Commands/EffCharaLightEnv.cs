using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffCharaLightEnv : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffCharaLightEnv;
        public override string Name => "EffCharaLightEnv";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("trEnvType")]
		public SEQ_DEF_TR_ENV TrEnvType { get; set; }
		[CommandValueName("enable")]
		public bool Enable { get; set; }

        public EffCharaLightEnv(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            TrEnvType = (SEQ_DEF_TR_ENV?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? true;
        }
    }
}
