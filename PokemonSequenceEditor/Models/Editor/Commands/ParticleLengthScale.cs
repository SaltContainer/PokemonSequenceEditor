using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleLengthScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleLengthScale;
        public override string Name => "ParticleLengthScale";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public SEQ_DEF_NODE Node { get; set; }
		public float BaseLen { get; set; }
		public bool[] Scale { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleLengthScale(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? 0;
            BaseLen = bdspCommand.Macro.GetValue("baseLen")?.ParseFloat() ?? 0.0f;
            Scale = bdspCommand.Macro.GetValue("scale")?.ParseBoolArray() ?? [true, true, true];
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
