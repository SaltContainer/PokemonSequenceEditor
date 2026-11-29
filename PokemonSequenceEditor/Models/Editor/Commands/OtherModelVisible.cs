using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OtherModelVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OtherModelVisible;
        public override string Name => "OtherModelVisible";
        public override string Color => "violet";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public OtherModelVisible(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? false;
        }
    }
}
