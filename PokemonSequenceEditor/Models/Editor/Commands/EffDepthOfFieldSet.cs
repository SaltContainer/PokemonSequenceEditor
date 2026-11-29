using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffDepthOfFieldSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffDepthOfFieldSet;
        public override string Name => "EffDepthOfFieldSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("autoFocus")]
		public bool AutoFocus { get; set; }
		[CommandValueName("fNum")]
		public float FNum { get; set; }
		[CommandValueName("focusDistance")]
		public float FocusDistance { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffDepthOfFieldSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            AutoFocus = values.GetValueOrDefault("autoFocus")?.ParseBool() ?? false;
            FNum = values.GetValueOrDefault("fNum")?.ParseFloat() ?? 2.0f;
            FocusDistance = values.GetValueOrDefault("focusDistance")?.ParseFloat() ?? 100.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}
