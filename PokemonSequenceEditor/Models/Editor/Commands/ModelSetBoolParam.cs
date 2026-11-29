using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetBoolParam : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetBoolParam;
        public override string Name => "ModelSetBoolParam";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("materialName")]
		public string MaterialName { get; set; }
		[CommandValueName("paramName")]
		public string ParamName { get; set; }
		[CommandValueName("value")]
		public bool Value { get; set; }

        public ModelSetBoolParam(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MaterialName = values.GetValueOrDefault("materialName")?.ParseString() ?? string.Empty;
            ParamName = values.GetValueOrDefault("paramName")?.ParseString() ?? string.Empty;
            Value = values.GetValueOrDefault("vertical")?.ParseBool() ?? false;
        }
    }
}
