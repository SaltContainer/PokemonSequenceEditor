using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffCharaLightFile : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffCharaLightFile;
        public override string Name => "EffCharaLightFile";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("envfile")]
		public string Envfile { get; set; }
		[CommandValueName("enable")]
		public bool Enable { get; set; }

        public EffCharaLightFile(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Envfile = values.GetValueOrDefault("envfile")?.ParseString() ?? string.Empty;
            Enable = values.GetValueOrDefault("enable")?.ParseBool() ?? true;
        }
    }
}
