using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraCheckGroundFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraCheckGroundFlg;
        public override string Name => "SubCameraCheckGroundFlg";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("flg")]
		public bool Flg { get; set; }

        public SubCameraCheckGroundFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Flg = bdspCommand.Macro.GetValue("flg")?.ParseBool() ?? true;
        }
    }
}
