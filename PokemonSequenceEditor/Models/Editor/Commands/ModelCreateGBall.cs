using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelCreateGBall : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelCreateGBall;
        public override string Name => "ModelCreateGBall";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "PreloadModelGBall";

		[CommandValueName("drawType")]
		public SEQ_DEF_DRAWTYPE DrawType { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }
		[CommandValueName("trgChara")]
		public SEQ_DEF_TRAINER TrgChara { get; set; }
		[CommandValueName("animeType")]
		public BALL_ANIME AnimeType { get; set; }

        public ModelCreateGBall(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            DrawType = (SEQ_DEF_DRAWTYPE?)bdspCommand.Macro.GetValue("drawType")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
            TrgChara = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trgChara")?.ParseInt() ?? 0;
            AnimeType = (BALL_ANIME?)bdspCommand.Macro.GetValue("animeType")?.ParseInt() ?? 0;
        }
    }
}
