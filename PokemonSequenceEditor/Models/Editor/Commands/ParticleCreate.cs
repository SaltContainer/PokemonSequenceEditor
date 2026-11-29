using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("file")]
		public string File { get; set; }
		[CommandValueName("isBallEffect")]
		public bool IsBallEffect { get; set; }
		[CommandValueName("isCapture")]
		public bool IsCapture { get; set; }
		[CommandValueName("isStreamLineEffect")]
		public bool IsStreamLineEffect { get; set; }
		[CommandValueName("isAttrEffect")]
		public bool IsAttrEffect { get; set; }
		[CommandValueName("index")]
		public int Index { get; set; }
		[CommandValueName("isMulti")]
		public bool IsMulti { get; set; }
		[CommandValueName("drawType")]
		public SEQ_DEF_EFF_DRAWTYPE DrawType { get; set; }
		[CommandValueName("rotOrder")]
		public SEQ_DEF_ROTATE_ORDER RotOrder { get; set; }
		[CommandValueName("forceCalc")]
		public int ForceCalc { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }
		[CommandValueName("deleteType")]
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
