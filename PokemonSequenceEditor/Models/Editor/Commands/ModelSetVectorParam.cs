using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetVectorParam : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetVectorParam;
        public override string Name => "ModelSetVectorParam";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		public string MaterialName { get; set; }
		public string ParamName { get; set; }
		public Vector3 Value { get; set; }

        public ModelSetVectorParam(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MaterialName = bdspCommand.Macro.GetValue("materialName")?.ParseString() ?? string.Empty;
            ParamName = bdspCommand.Macro.GetValue("paramName")?.ParseString() ?? string.Empty;
            Value = bdspCommand.Macro.GetValue("value")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
