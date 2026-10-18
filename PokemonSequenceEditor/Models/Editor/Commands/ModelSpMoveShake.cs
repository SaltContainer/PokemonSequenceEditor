using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSpMoveShake : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSpMoveShake;
        public override string Name => "ModelSpMoveShake";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		public float Srate { get; set; }
		public float Erate { get; set; }
		public float Sdec { get; set; }
		public float Edec { get; set; }
		public SEQ_DEF_AXIS Axis { get; set; }

        public ModelSpMoveShake(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Srate = bdspCommand.Macro.GetValue("srate")?.ParseFloat() ?? 0.0f;
            Erate = bdspCommand.Macro.GetValue("erate")?.ParseFloat() ?? 0.0f;
            Sdec = bdspCommand.Macro.GetValue("sdec")?.ParseFloat() ?? 0.0f;
            Edec = bdspCommand.Macro.GetValue("edec")?.ParseFloat() ?? 0.0f;
            Axis = (SEQ_DEF_AXIS?)bdspCommand.Macro.GetValue("axis")?.ParseInt() ?? 0;
        }
    }
}
