using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("file")]
		public string File { get; set; }
		[CommandValueName("isMulti")]
		public bool IsMulti { get; set; }
		[CommandValueName("drawType")]
		public SEQ_DEF_DRAWTYPE DrawType { get; set; }
		[CommandValueName("rotOrder")]
		public SEQ_DEF_ROTATE_ORDER RotOrder { get; set; }
		[CommandValueName("castShadow")]
		public bool CastShadow { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public ModelCreate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            File = values.GetValueOrDefault("file")?.ParseString() ?? string.Empty;
            IsMulti = values.GetValueOrDefault("isMulti")?.ParseBool() ?? false;
            DrawType = (SEQ_DEF_DRAWTYPE?)values.GetValueOrDefault("drawType")?.ParseInt() ?? 0;
            RotOrder = (SEQ_DEF_ROTATE_ORDER?)values.GetValueOrDefault("rotOrder")?.ParseInt() ?? 0;
            CastShadow = values.GetValueOrDefault("castShadow")?.ParseBool() ?? false;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}
