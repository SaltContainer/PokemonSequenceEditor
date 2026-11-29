using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonRotatePoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonRotatePoke;
        public override string Name => "ContestPokemonRotatePoke";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgPoke")]
		public SEQ_DEF_POS TrgPoke { get; set; }
		[CommandValueName("dirPoke")]
		public SEQ_DEF_POS DirPoke { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE Node { get; set; }
		[CommandValueName("ofs")]
		public float Ofs { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ContestPokemonRotatePoke(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            TrgPoke = (SEQ_DEF_POS?)values.GetValueOrDefault("trgPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            DirPoke = (SEQ_DEF_POS?)values.GetValueOrDefault("dirPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)values.GetValueOrDefault("node")?.ParseInt() ?? 0;
            Ofs = values.GetValueOrDefault("ofs")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
