using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.EffStencilBufferEnable)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.EffStencilBufferEnable)]
    public class EffStencilBufferEnable : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffStencilBufferEnable;
        public override string Name => "EffStencilBufferEnable";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("trgNo1")]
        [DefaultValue(0)]
		public SEQ_STENCIL_TARGET TrgNo1 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("grpNo1Start")]
        [DefaultValue(0)]
		public int GrpNo1Start { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("grpNo1End")]
        [DefaultValue(0)]
		public int GrpNo1End { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("trgNo2")]
        [DefaultValue(0)]
		public SEQ_STENCIL_TARGET TrgNo2 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("grpNo2Start")]
        [DefaultValue(0)]
		public int GrpNo2Start { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("grpNo2End")]
        [DefaultValue(0)]
		public int GrpNo2End { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("trgNo3")]
        [DefaultValue(0)]
		public SEQ_STENCIL_TARGET TrgNo3 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("grpNo3Start")]
        [DefaultValue(0)]
		public int GrpNo3Start { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("grpNo3End")]
        [DefaultValue(0)]
		public int GrpNo3End { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("trgNo4")]
        [DefaultValue(0)]
		public SEQ_STENCIL_TARGET TrgNo4 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("grpNo4Start")]
        [DefaultValue(0)]
		public int GrpNo4Start { get; set; }
        
		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("grpNo4End")]
        [DefaultValue(0)]
		public int GrpNo4End { get; set; }

        public EffStencilBufferEnable(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
