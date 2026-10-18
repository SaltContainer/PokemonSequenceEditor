using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffStencilBufferEnable : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffStencilBufferEnable;
        public override string Name => "EffStencilBufferEnable";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_STENCIL_TARGET TrgNo1 { get; set; }
		public int GrpNo1Start { get; set; }
		public int GrpNo1End { get; set; }
		public SEQ_STENCIL_TARGET TrgNo2 { get; set; }
		public int GrpNo2Start { get; set; }
		public int GrpNo2End { get; set; }
		public SEQ_STENCIL_TARGET TrgNo3 { get; set; }
		public int GrpNo3Start { get; set; }
		public int GrpNo3End { get; set; }
		public SEQ_STENCIL_TARGET TrgNo4 { get; set; }
		public int GrpNo4Start { get; set; }
		public int GrpNo4End { get; set; }

        public EffStencilBufferEnable(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TrgNo1 = (SEQ_STENCIL_TARGET?)bdspCommand.Macro.GetValue("trgNo1")?.ParseInt() ?? 0;
            GrpNo1Start = bdspCommand.Macro.GetValue("grpNo1Start")?.ParseInt() ?? 0;
            GrpNo1End = bdspCommand.Macro.GetValue("grpNo1End")?.ParseInt() ?? 0;
            TrgNo2 = (SEQ_STENCIL_TARGET?)bdspCommand.Macro.GetValue("trgNo2")?.ParseInt() ?? 0;
            GrpNo2Start = bdspCommand.Macro.GetValue("grpNo2Start")?.ParseInt() ?? 0;
            GrpNo2End = bdspCommand.Macro.GetValue("grpNo2End")?.ParseInt() ?? 0;
            TrgNo3 = (SEQ_STENCIL_TARGET?)bdspCommand.Macro.GetValue("trgNo3")?.ParseInt() ?? 0;
            GrpNo3Start = bdspCommand.Macro.GetValue("grpNo3Start")?.ParseInt() ?? 0;
            GrpNo3End = bdspCommand.Macro.GetValue("grpNo3End")?.ParseInt() ?? 0;
            TrgNo4 = (SEQ_STENCIL_TARGET?)bdspCommand.Macro.GetValue("trgNo4")?.ParseInt() ?? 0;
            GrpNo4Start = bdspCommand.Macro.GetValue("grpNo4Start")?.ParseInt() ?? 0;
            GrpNo4End = bdspCommand.Macro.GetValue("grpNo4End")?.ParseInt() ?? 0;
        }
    }
}
