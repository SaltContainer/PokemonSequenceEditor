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

        public ModelSetFloatParam(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MaterialName = bdspCommand.Macro.GetValue("materialName")?.ParseString() ?? string.Empty;
            ParamName = bdspCommand.Macro.GetValue("paramName")?.ParseString() ?? string.Empty;
            Value = bdspCommand.Macro.GetValue("value")?.ParseFloat() ?? 0.0f;
        }
    }
}
