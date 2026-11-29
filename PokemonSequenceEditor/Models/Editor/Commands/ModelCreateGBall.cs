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

        public ModelCreateGBall(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            DrawType = (SEQ_DEF_DRAWTYPE?)values.GetValueOrDefault("drawType")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
            TrgChara = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trgChara")?.ParseInt() ?? 0;
            AnimeType = (BALL_ANIME?)values.GetValueOrDefault("animeType")?.ParseInt() ?? 0;
        }
    }
}
