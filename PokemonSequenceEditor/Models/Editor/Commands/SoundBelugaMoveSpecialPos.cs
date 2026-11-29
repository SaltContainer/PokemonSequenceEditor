using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundBelugaMoveSpecialPos : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundBelugaMoveSpecialPos;
        public override string Name => "SoundBelugaMoveSpecialPos";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("pos")]
		public SEQ_DEF_SPPOS Pos { get; set; }
		[CommandValueName("ofs")]
		public Vector3 Ofs { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }

        public SoundBelugaMoveSpecialPos(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Pos = (SEQ_DEF_SPPOS?)values.GetValueOrDefault("pos")?.ParseInt() ?? 0;
            Ofs = values.GetValueOrDefault("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? true;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? true;
        }
    }
}
