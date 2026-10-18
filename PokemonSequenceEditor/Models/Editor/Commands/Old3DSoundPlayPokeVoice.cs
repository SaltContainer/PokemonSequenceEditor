using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundPlayPokeVoice : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundPlayPokeVoice;
        public override string Name => "Old3DSoundPlayPokeVoice";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public VOICE_TYPE PlayType { get; set; }
		public string VoiceName { get; set; }
		public bool IsPinch { get; set; }
		public bool IsGPoke { get; set; }

        public Old3DSoundPlayPokeVoice(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            PlayType = (VOICE_TYPE?)bdspCommand.Macro.GetValue("playType")?.ParseInt() ?? 0;
            VoiceName = bdspCommand.Macro.GetValue("voiceName")?.ParseString() ?? string.Empty;
            IsPinch = bdspCommand.Macro.GetValue("IsPinch")?.ParseBool() ?? false;
            IsGPoke = bdspCommand.Macro.GetValue("isGPoke")?.ParseBool() ?? false;
        }
    }
}
