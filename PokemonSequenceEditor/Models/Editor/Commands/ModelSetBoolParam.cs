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

		public string MaterialName { get; set; }
		public string ParamName { get; set; }
		public bool Value { get; set; }

        public ModelSetBoolParam(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MaterialName = bdspCommand.Macro.GetValue("materialName")?.ParseString() ?? string.Empty;
            ParamName = bdspCommand.Macro.GetValue("paramName")?.ParseString() ?? string.Empty;
            Value = bdspCommand.Macro.GetValue("vertical")?.ParseBool() ?? false;
        }
    }
}
