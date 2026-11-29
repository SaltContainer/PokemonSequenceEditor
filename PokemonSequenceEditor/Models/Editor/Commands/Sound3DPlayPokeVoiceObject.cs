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

        public Sound3DPlayPokeVoiceObject(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = values.GetValueOrDefault("node")?.ParseString() ?? string.Empty;
            PlayType = (VOICE_TYPE?)values.GetValueOrDefault("playType")?.ParseInt() ?? 0;
            VoiceName = values.GetValueOrDefault("voiceName")?.ParseString() ?? string.Empty;
        }
    }
}
