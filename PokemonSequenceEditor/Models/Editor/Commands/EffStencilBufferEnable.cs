using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("trgNo1")]
		public SEQ_STENCIL_TARGET TrgNo1 { get; set; }
		[CommandValueName("grpNo1Start")]
		public int GrpNo1Start { get; set; }
		[CommandValueName("grpNo1End")]
		public int GrpNo1End { get; set; }
		[CommandValueName("trgNo2")]
		public SEQ_STENCIL_TARGET TrgNo2 { get; set; }
		[CommandValueName("grpNo2Start")]
		public int GrpNo2Start { get; set; }
		[CommandValueName("grpNo2End")]
		public int GrpNo2End { get; set; }
		[CommandValueName("trgNo3")]
		public SEQ_STENCIL_TARGET TrgNo3 { get; set; }
		[CommandValueName("grpNo3Start")]
		public int GrpNo3Start { get; set; }
		[CommandValueName("grpNo3End")]
		public int GrpNo3End { get; set; }
		[CommandValueName("trgNo4")]
		public SEQ_STENCIL_TARGET TrgNo4 { get; set; }
		[CommandValueName("grpNo4Start")]
		public int GrpNo4Start { get; set; }
		[CommandValueName("grpNo4End")]
		public int GrpNo4End { get; set; }

        public EffStencilBufferEnable(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            TrgNo1 = (SEQ_STENCIL_TARGET?)values.GetValueOrDefault("trgNo1")?.ParseInt() ?? 0;
            GrpNo1Start = values.GetValueOrDefault("grpNo1Start")?.ParseInt() ?? 0;
            GrpNo1End = values.GetValueOrDefault("grpNo1End")?.ParseInt() ?? 0;
            TrgNo2 = (SEQ_STENCIL_TARGET?)values.GetValueOrDefault("trgNo2")?.ParseInt() ?? 0;
            GrpNo2Start = values.GetValueOrDefault("grpNo2Start")?.ParseInt() ?? 0;
            GrpNo2End = values.GetValueOrDefault("grpNo2End")?.ParseInt() ?? 0;
            TrgNo3 = (SEQ_STENCIL_TARGET?)values.GetValueOrDefault("trgNo3")?.ParseInt() ?? 0;
            GrpNo3Start = values.GetValueOrDefault("grpNo3Start")?.ParseInt() ?? 0;
            GrpNo3End = values.GetValueOrDefault("grpNo3End")?.ParseInt() ?? 0;
            TrgNo4 = (SEQ_STENCIL_TARGET?)values.GetValueOrDefault("trgNo4")?.ParseInt() ?? 0;
            GrpNo4Start = values.GetValueOrDefault("grpNo4Start")?.ParseInt() ?? 0;
            GrpNo4End = values.GetValueOrDefault("grpNo4End")?.ParseInt() ?? 0;
        }
    }
}
