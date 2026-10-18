using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationDoubleIntro : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationDoubleIntro;
        public override string Name => "SubCameraAnimationDoubleIntro";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public string Envfile { get; set; }
		public string MotfileA { get; set; }
		public string MotfileB { get; set; }
		public string MotfileC { get; set; }
		public SEQ_DEF_POS TrgA { get; set; }
		public SEQ_DEF_POS TrgB { get; set; }
		public SEQ_DEF_NODE Node { get; set; }
		public Vector3 Pos { get; set; }
		public bool IsFlip { get; set; }
		public bool IsRot { get; set; }
		public bool ForceUpdate { get; set; }

        public SubCameraAnimationDoubleIntro(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Envfile = bdspCommand.Macro.GetValue("envfile")?.ParseString() ?? string.Empty;
            MotfileA = bdspCommand.Macro.GetValue("motfileA")?.ParseString() ?? string.Empty;
            MotfileB = bdspCommand.Macro.GetValue("motfileB")?.ParseString() ?? string.Empty;
            MotfileC = bdspCommand.Macro.GetValue("motfileC")?.ParseString() ?? string.Empty;
            TrgA = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trgA")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            TrgB = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trgB")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? 0;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
        }
    }
}
