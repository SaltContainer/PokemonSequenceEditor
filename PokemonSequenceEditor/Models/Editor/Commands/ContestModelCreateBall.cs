using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestModelCreateBall : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestModelCreateBall;
        public override string Name => "ContestModelCreateBall";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "PreloadModelBall";

		public int Index { get; set; }
		public SEQ_DEF_TRAINER TrgChara { get; set; }
		public BALL_ANIME AnimeType { get; set; }
		public SEQ_DEF_DRAWTYPE DrawType { get; set; }
		public bool SubCamera { get; set; }

        public ContestModelCreateBall(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Index = bdspCommand.Macro.GetValue("index")?.ParseInt() ?? -1;
            TrgChara = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trgChara")?.ParseInt() ?? 0;
            AnimeType = (BALL_ANIME?)bdspCommand.Macro.GetValue("animeType")?.ParseInt() ?? 0;
            DrawType = (SEQ_DEF_DRAWTYPE?)bdspCommand.Macro.GetValue("drawType")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}
