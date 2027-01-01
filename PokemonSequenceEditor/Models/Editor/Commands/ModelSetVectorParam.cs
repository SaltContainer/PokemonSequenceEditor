using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.ModelSetVectorParam)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.ModelSetVectorParam)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.ModelSetVectorParam)]
    public class ModelSetVectorParam : EditorSequenceFileCommand
    {
        public override BDSPCommandNo CommandNo => BDSPCommandNo.ModelSetVectorParam;
        public override string Name => "ModelSetVectorParam";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("materialName")]
        [DefaultValue("")]
		public string MaterialName { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("paramName")]
        [DefaultValue("")]
		public string ParamName { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("value")]
        [DefaultValue(new float[] {0.0f, 0.0f, 0.0f})]
		public Vector3 Value { get; set; }

        public ModelSetVectorParam(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
