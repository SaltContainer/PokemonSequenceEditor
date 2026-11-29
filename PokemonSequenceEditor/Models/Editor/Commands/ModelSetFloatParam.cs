using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetFloatParam : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetFloatParam;
        public override string Name => "ModelSetFloatParam";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("materialName")]
		public string MaterialName { get; set; }
		[CommandValueName("paramName")]
		public string ParamName { get; set; }
		[CommandValueName("value")]
		public float Value { get; set; }

        public ModelSetFloatParam(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MaterialName = values.GetValueOrDefault("materialName")?.ParseString() ?? string.Empty;
            ParamName = values.GetValueOrDefault("paramName")?.ParseString() ?? string.Empty;
            Value = values.GetValueOrDefault("value")?.ParseFloat() ?? 0.0f;
        }
    }
}
