using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelCreate;
        public override string Name => "ModelCreate";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "PreloadModel";

		public string File { get; set; }
		public bool IsMulti { get; set; }
		public SEQ_DEF_DRAWTYPE DrawType { get; set; }
		public SEQ_DEF_ROTATE_ORDER RotOrder { get; set; }
		public bool CastShadow { get; set; }
		public bool SubCamera { get; set; }

        public ModelCreate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
            IsMulti = bdspCommand.Macro.GetValue("isMulti")?.ParseBool() ?? false;
            DrawType = (SEQ_DEF_DRAWTYPE?)bdspCommand.Macro.GetValue("drawType")?.ParseInt() ?? 0;
            RotOrder = (SEQ_DEF_ROTATE_ORDER?)bdspCommand.Macro.GetValue("rotOrder")?.ParseInt() ?? 0;
            CastShadow = bdspCommand.Macro.GetValue("castShadow")?.ParseBool() ?? false;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}
