using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class GPokemonEffectVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.GPokemonEffectVisible;
        public override string Name => "GPokemonEffectVisible";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("obj")]
		public SEQ_DEF_MOVETYPE Obj { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }
		[CommandValueName("fade")]
		public bool Fade { get; set; }

        public GPokemonEffectVisible(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Obj = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("obj")?.ParseInt() ?? 0;
            Visible = values.GetValueOrDefault("visible")?.ParseBool() ?? false;
            Fade = values.GetValueOrDefault("fade")?.ParseBool() ?? false;
        }
    }
}
