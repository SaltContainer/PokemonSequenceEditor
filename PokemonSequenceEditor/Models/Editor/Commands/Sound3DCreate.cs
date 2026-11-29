using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Sound3DCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Sound3DCreate;
        public override string Name => "Sound3DCreate";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("regist")]
		public string Regist { get; set; }
		[CommandValueName("isVoice")]
		public bool IsVoice { get; set; }

        public Sound3DCreate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Regist = values.GetValueOrDefault("regist")?.ParseString() ?? string.Empty;
            IsVoice = values.GetValueOrDefault("isVoice")?.ParseBool() ?? false;
        }
    }
}
