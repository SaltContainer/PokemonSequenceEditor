using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetConstantColor : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetConstantColor;
        public override string Name => "ModelSetConstantColor";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("matName")]
		public string MatName { get; set; }
		[CommandValueName("colNo")]
		public int ColNo { get; set; }
		[CommandValueName("col")]
		public Vector3 Col { get; set; }
		[CommandValueName("alpha")]
		public float Alpha { get; set; }

        public ModelSetConstantColor(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MatName = bdspCommand.Macro.GetValue("matName")?.ParseString() ?? string.Empty;
            ColNo = bdspCommand.Macro.GetValue("colNo")?.ParseInt() ?? -1;
            Col = bdspCommand.Macro.GetValue("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Alpha = bdspCommand.Macro.GetValue("alpha")?.ParseFloat() ?? 1.0f;
        }
    }
}
