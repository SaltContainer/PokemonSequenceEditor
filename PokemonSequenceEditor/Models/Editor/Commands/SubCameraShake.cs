using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("srate")]
		public float Srate { get; set; }
		[CommandValueName("erate")]
		public float Erate { get; set; }
		[CommandValueName("dec")]
		public float Dec { get; set; }
		[CommandValueName("axis")]
		public SEQ_DEF_AXIS Axis { get; set; }
		[CommandValueName("pos")]
		public bool Pos { get; set; }
		[CommandValueName("trg")]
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
