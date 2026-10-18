using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraShake : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraShake;
        public override string Name => "SubCameraShake";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		public float Srate { get; set; }
		public float Erate { get; set; }
		public float Dec { get; set; }
		public SEQ_DEF_AXIS Axis { get; set; }
		public bool Pos { get; set; }
		public bool Trg { get; set; }

        public SubCameraShake(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Srate = bdspCommand.Macro.GetValue("srate")?.ParseFloat() ?? 0.0f;
            Erate = bdspCommand.Macro.GetValue("erate")?.ParseFloat() ?? 0.0f;
            Dec = bdspCommand.Macro.GetValue("dec")?.ParseFloat() ?? 0.0f;
            Axis = (SEQ_DEF_AXIS?)bdspCommand.Macro.GetValue("axis")?.ParseInt() ?? 0;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseBool() ?? true;
            Trg = bdspCommand.Macro.GetValue("trg")?.ParseBool() ?? true;
        }
    }
}
