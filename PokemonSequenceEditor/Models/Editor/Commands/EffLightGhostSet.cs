using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffLightGhostSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffLightGhostSet;
        public override string Name => "EffLightGhostSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_LG_LUM LumFactor { get; set; }
		public SEQ_DEF_LG_SHAPE LightGhostShape { get; set; }
		public Vector3 SrcPos { get; set; }
		public Vector3 LgColor { get; set; }
		public float Intensity { get; set; }
		public float SizeScale { get; set; }
		public float DistScale { get; set; }
		public float Vignette { get; set; }
		public float Distortion { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool SubCamera { get; set; }

        public EffLightGhostSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            LumFactor = (SEQ_DEF_LG_LUM?)bdspCommand.Macro.GetValue("lumFactor")?.ParseInt() ?? 0;
            LightGhostShape = (SEQ_DEF_LG_SHAPE?)bdspCommand.Macro.GetValue("lightGhostShape")?.ParseInt() ?? 0;
            SrcPos = bdspCommand.Macro.GetValue("srcPos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            LgColor = bdspCommand.Macro.GetValue("lgColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Intensity = bdspCommand.Macro.GetValue("intensity")?.ParseFloat() ?? 1.0f;
            SizeScale = bdspCommand.Macro.GetValue("sizeScale")?.ParseFloat() ?? 1.0f;
            DistScale = bdspCommand.Macro.GetValue("distScale")?.ParseFloat() ?? 1.0f;
            Vignette = bdspCommand.Macro.GetValue("vignette")?.ParseFloat() ?? 1.0f;
            Distortion = bdspCommand.Macro.GetValue("distortion")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}
