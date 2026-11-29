using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class BelugaSoundPlayVoice : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BelugaSoundPlayVoice;
        public override string Name => "BelugaSoundPlayVoice";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("player")]
		public int Player { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("voiceType")]
		public VOICE_TYPE VoiceType { get; set; }

        public BelugaSoundPlayVoice(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Player = bdspCommand.Macro.GetValue("player")?.ParseInt() ?? -1;
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            VoiceType = (VOICE_TYPE?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
        }
    }
}
