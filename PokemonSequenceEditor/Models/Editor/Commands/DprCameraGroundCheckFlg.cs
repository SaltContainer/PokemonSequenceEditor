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

		public bool IsEnable { get; set; }
		public float Height { get; set; }
		public bool IsFreeze { get; set; }

        public DprCameraGroundCheckFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? false;
            Height = bdspCommand.Macro.GetValue("height")?.ParseFloat() ?? 0.1f;
            IsFreeze = bdspCommand.Macro.GetValue("isFreeze")?.ParseBool() ?? false;
        }
    }
}
