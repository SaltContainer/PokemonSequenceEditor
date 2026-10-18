using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleCreate;
        public override string Name => "ParticleCreate";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "PreloadParticle";

		public string File { get; set; }
		public bool IsBallEffect { get; set; }
		public bool IsCapture { get; set; }
		public bool IsStreamLineEffect { get; set; }
		public bool IsAttrEffect { get; set; }
		public int Index { get; set; }
		public bool IsMulti { get; set; }
		public SEQ_DEF_EFF_DRAWTYPE DrawType { get; set; }
		public SEQ_DEF_ROTATE_ORDER RotOrder { get; set; }
		public int ForceCalc { get; set; }
		public bool SubCamera { get; set; }
		public SEQ_DEF_PARTICLE_DELETE DeleteType { get; set; }

        public ParticleCreate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
            IsBallEffect = bdspCommand.Macro.GetValue("isBallEffect")?.ParseBool() ?? false;
            IsCapture = bdspCommand.Macro.GetValue("isCapture")?.ParseBool() ?? false;
            IsStreamLineEffect = bdspCommand.Macro.GetValue("isStreamLineEffect")?.ParseBool() ?? false;
            IsAttrEffect = bdspCommand.Macro.GetValue("isAttrEffect")?.ParseBool() ?? false;
            Index = bdspCommand.Macro.GetValue("index")?.ParseInt() ?? -1;
            IsMulti = bdspCommand.Macro.GetValue("isMulti")?.ParseBool() ?? false;
            DrawType = (SEQ_DEF_EFF_DRAWTYPE?)bdspCommand.Macro.GetValue("drawType")?.ParseInt() ?? 0;
            RotOrder = (SEQ_DEF_ROTATE_ORDER?)bdspCommand.Macro.GetValue("rotOrder")?.ParseInt() ?? 0;
            ForceCalc = bdspCommand.Macro.GetValue("forceCalc")?.ParseInt() ?? -1;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
            DeleteType = (SEQ_DEF_PARTICLE_DELETE?)bdspCommand.Macro.GetValue("deleteType")?.ParseInt() ?? 0;
        }
    }
}
