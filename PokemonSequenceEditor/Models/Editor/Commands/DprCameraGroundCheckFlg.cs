using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraGroundCheckFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraGroundCheckFlg;
        public override string Name => "DprCameraGroundCheckFlg";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("height")]
		public float Height { get; set; }
		[CommandValueName("isFreeze")]
		public bool IsFreeze { get; set; }

        public DprCameraGroundCheckFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? false;
            Height = bdspCommand.Macro.GetValue("height")?.ParseFloat() ?? 0.1f;
            IsFreeze = bdspCommand.Macro.GetValue("isFreeze")?.ParseBool() ?? false;
        }
    }
}
