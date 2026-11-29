using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleSpMoveShake : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleSpMoveShake;
        public override string Name => "ParticleSpMoveShake";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("srate")]
		public float Srate { get; set; }
		[CommandValueName("erate")]
		public float Erate { get; set; }
		[CommandValueName("sdec")]
		public float Sdec { get; set; }
		[CommandValueName("edec")]
		public float Edec { get; set; }
		[CommandValueName("axis")]
		public SEQ_DEF_AXIS Axis { get; set; }

        public ParticleSpMoveShake(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Srate = bdspCommand.Macro.GetValue("srate")?.ParseFloat() ?? 0.0f;
            Erate = bdspCommand.Macro.GetValue("erate")?.ParseFloat() ?? 0.0f;
            Sdec = bdspCommand.Macro.GetValue("sdec")?.ParseFloat() ?? 0.0f;
            Edec = bdspCommand.Macro.GetValue("edec")?.ParseFloat() ?? 0.0f;
            Axis = (SEQ_DEF_AXIS?)bdspCommand.Macro.GetValue("axis")?.ParseInt() ?? 0;
        }
    }
}
