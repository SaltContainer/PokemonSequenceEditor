using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Sound3DPlayVoice : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Sound3DPlayVoice;
        public override string Name => "Sound3DPlayVoice";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public string VoiceType { get; set; }
		public bool Is2DSound { get; set; }
		public bool IsPinch { get; set; }
		public bool IsGPoke { get; set; }

        public Sound3DPlayVoice(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            VoiceType = bdspCommand.Macro.GetValue("voiceType")?.ParseString() ?? string.Empty;
            Is2DSound = bdspCommand.Macro.GetValue("is2DSound")?.ParseBool() ?? false;
            IsPinch = bdspCommand.Macro.GetValue("IsPinch")?.ParseBool() ?? false;
            IsGPoke = bdspCommand.Macro.GetValue("isGPoke")?.ParseBool() ?? false;
        }
    }
}
