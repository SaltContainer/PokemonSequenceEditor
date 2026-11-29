using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffCharaLightEnv : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffCharaLightEnv;
        public override string Name => "EffCharaLightEnv";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("trEnvType")]
		public SEQ_DEF_TR_ENV TrEnvType { get; set; }
		[CommandValueName("enable")]
		public bool Enable { get; set; }

        public EffCharaLightEnv(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            TrEnvType = (SEQ_DEF_TR_ENV?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            Enable = values.GetValueOrDefault("enable")?.ParseBool() ?? true;
        }
    }
}
