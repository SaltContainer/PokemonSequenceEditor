using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundBelugaFollowObj : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundBelugaFollowObj;
        public override string Name => "SoundBelugaFollowObj";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("followType")]
		public SEQ_DEF_FOLLOW FollowType { get; set; }
		[CommandValueName("trg")]
		public int Trg { get; set; }
		[CommandValueName("ofs")]
		public Vector3 Ofs { get; set; }

        public SoundBelugaFollowObj(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            FollowType = (SEQ_DEF_FOLLOW?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            Trg = values.GetValueOrDefault("trg")?.ParseInt() ?? -1;
            Ofs = values.GetValueOrDefault("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
