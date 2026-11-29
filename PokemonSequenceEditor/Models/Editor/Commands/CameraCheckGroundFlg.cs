using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraCheckGroundFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraCheckGroundFlg;
        public override string Name => "CameraCheckGroundFlg";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("flg")]
		public bool Flg { get; set; }

        public CameraCheckGroundFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Flg = bdspCommand.Macro.GetValue("flg")?.ParseBool() ?? true;
        }
    }
}
