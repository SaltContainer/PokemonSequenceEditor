using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonShaderFullPower : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonShaderFullPower;
        public override string Name => "PokemonShaderFullPower";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }

        public PokemonShaderFullPower(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
        }
    }
}
