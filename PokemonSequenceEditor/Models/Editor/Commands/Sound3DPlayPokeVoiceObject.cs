using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Sound3DPlayPokeVoiceObject : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Sound3DPlayPokeVoiceObject;
        public override string Name => "Sound3DPlayPokeVoiceObject";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("playType")]
		public VOICE_TYPE PlayType { get; set; }
		[CommandValueName("voiceName")]
		public string VoiceName { get; set; }

        public Sound3DPlayPokeVoiceObject(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            PlayType = (VOICE_TYPE?)bdspCommand.Macro.GetValue("playType")?.ParseInt() ?? 0;
            VoiceName = bdspCommand.Macro.GetValue("voiceName")?.ParseString() ?? string.Empty;
        }
    }
}
