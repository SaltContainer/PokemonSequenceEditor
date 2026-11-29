using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestUserPokemonAttackMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestUserPokemonAttackMotion;
        public override string Name => "ContestUserPokemonAttackMotion";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "CheckAttackMotionTimming";

		[CommandValueName("motion")]
		public SEQ_DEF_ATK_MOT Motion { get; set; }

        public ContestUserPokemonAttackMotion(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Motion = (SEQ_DEF_ATK_MOT?)values.GetValueOrDefault("motion")?.ParseInt() ?? 0;
        }
    }
}
