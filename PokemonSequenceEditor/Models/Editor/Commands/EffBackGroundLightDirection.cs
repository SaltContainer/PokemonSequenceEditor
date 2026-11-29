using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffBackGroundLightDirection : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffBackGroundLightDirection;
        public override string Name => "EffBackGroundLightDirection";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("reset")]
		public bool Reset { get; set; }
		[CommandValueName("dir")]
		public Vector3 Dir { get; set; }
		[CommandValueName("flip")]
		public bool Flip { get; set; }
		[CommandValueName("flipTrg")]
		public SEQ_DEF_POS FlipTrg { get; set; }

        public EffBackGroundLightDirection(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Reset = values.GetValueOrDefault("reset")?.ParseBool() ?? false;
            Dir = values.GetValueOrDefault("dir")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Flip = values.GetValueOrDefault("flip")?.ParseBool() ?? false;
            FlipTrg = (SEQ_DEF_POS?)values.GetValueOrDefault("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
        }
    }
}
