using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.TestSpecialCommand)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.TestSpecialCommand)]
    public class TestSpecialCommand : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TestSpecialCommand;
        public override string Name => "TestSpecialCommand";
        public override string Color => "Black";
        public override string Type => "";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("valType")]
        [DefaultValue(-1)]
		public int ValType { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("valInt")]
        [DefaultValue(-1)]
		public int ValInt { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("ValVec")]
        [DefaultValue(new float[] {0.0f, 0.0f, 0.0f})]
		public Vector3 ValVec { get; set; }

        public TestSpecialCommand(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
