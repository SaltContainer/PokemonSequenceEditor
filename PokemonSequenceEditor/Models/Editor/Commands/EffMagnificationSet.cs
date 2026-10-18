using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffMagnificationSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffMagnificationSet;
        public override string Name => "EffMagnificationSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public float DisperX { get; set; }
		public float DisperY { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool SubCamera { get; set; }

        public EffMagnificationSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            DisperX = bdspCommand.Macro.GetValue("disperX")?.ParseFloat() ?? 0.0f;
            DisperY = bdspCommand.Macro.GetValue("disperY")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}
