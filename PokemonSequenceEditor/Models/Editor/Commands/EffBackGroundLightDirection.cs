using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.EffBackGroundLightDirection)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.EffBackGroundLightDirection)]
    public class EffBackGroundLightDirection : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffBackGroundLightDirection;
        public override string Name => "EffBackGroundLightDirection";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("reset")]
        [DefaultValue(false)]
		public bool Reset { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("dir")]
        [DefaultValue(new float[] {0.0f, 0.0f, 0.0f})]
		public Vector3 Dir { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("flip")]
        [DefaultValue(false)]
		public bool Flip { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("flipTrg")]
        [DefaultValue(SEQ_DEF_POS.SEQ_DEF_POS_DEF)]
		public SEQ_DEF_POS FlipTrg { get; set; }

        public EffBackGroundLightDirection(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
