using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelCreateBall : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelCreateBall;
        public override string Name => "ModelCreateBall";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "PreloadModelBall";

		[CommandValueName("index")]
		public int Index { get; set; }
		[CommandValueName("trgChara")]
		public SEQ_DEF_TRAINER TrgChara { get; set; }
		[CommandValueName("animeType")]
		public BALL_ANIME AnimeType { get; set; }
		[CommandValueName("drawType")]
		public SEQ_DEF_DRAWTYPE DrawType { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public ModelCreateBall(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Index = values.GetValueOrDefault("index")?.ParseInt() ?? -1;
            TrgChara = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trgChara")?.ParseInt() ?? 0;
            AnimeType = (BALL_ANIME?)values.GetValueOrDefault("animeType")?.ParseInt() ?? 0;
            DrawType = (SEQ_DEF_DRAWTYPE?)values.GetValueOrDefault("drawType")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}
