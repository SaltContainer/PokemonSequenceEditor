using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundPlayVoice : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundPlayVoice;
        public override string Name => "Old3DSoundPlayVoice";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("voiceType")]
		public string VoiceType { get; set; }
		[CommandValueName("is2DSound")]
		public bool Is2DSound { get; set; }
		[CommandValueName("isPinch")]
		public bool IsPinch { get; set; }
		[CommandValueName("isGPoke")]
		public bool IsGPoke { get; set; }

        public Old3DSoundPlayVoice(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            VoiceType = bdspCommand.Macro.GetValue("voiceType")?.ParseString() ?? string.Empty;
            Is2DSound = bdspCommand.Macro.GetValue("is2DSound")?.ParseBool() ?? false;
            IsPinch = bdspCommand.Macro.GetValue("IsPinch")?.ParseBool() ?? false;
            IsGPoke = bdspCommand.Macro.GetValue("isGPoke")?.ParseBool() ?? false;
        }
    }
}
