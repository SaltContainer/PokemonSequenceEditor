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

		public SEQ_DEF_FOLLOW FollowType { get; set; }
		public int Trg { get; set; }
		public Vector3 Ofs { get; set; }

        public SoundBelugaFollowObj(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            FollowType = (SEQ_DEF_FOLLOW?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            Trg = bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? -1;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
