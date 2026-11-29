using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialChainAttakDefine : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialChainAttakDefine;
        public override string Name => "SpecialChainAttakDefine";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "CheckSpecialChainAttakDefine";

		[CommandValueName("start1")]
		public int Start1 { get; set; }
		[CommandValueName("end1")]
		public int End1 { get; set; }
		[CommandValueName("start2")]
		public int Start2 { get; set; }
		[CommandValueName("end2")]
		public int End2 { get; set; }
		[CommandValueName("start3")]
		public int Start3 { get; set; }
		[CommandValueName("end3")]
		public int End3 { get; set; }
		[CommandValueName("start4")]
		public int Start4 { get; set; }
		[CommandValueName("end4")]
		public int End4 { get; set; }
		[CommandValueName("start5")]
		public int Start5 { get; set; }
		[CommandValueName("end5")]
		public int End5 { get; set; }
		[CommandValueName("start6")]
		public int Start6 { get; set; }
		[CommandValueName("end6")]
		public int End6 { get; set; }

        public SpecialChainAttakDefine(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Start1 = values.GetValueOrDefault("start1")?.ParseInt() ?? -1;
            End1 = values.GetValueOrDefault("end1")?.ParseInt() ?? -1;
            Start2 = values.GetValueOrDefault("start2")?.ParseInt() ?? -1;
            End2 = values.GetValueOrDefault("end2")?.ParseInt() ?? -1;
            Start3 = values.GetValueOrDefault("start3")?.ParseInt() ?? -1;
            End3 = values.GetValueOrDefault("end3")?.ParseInt() ?? -1;
            Start4 = values.GetValueOrDefault("start4")?.ParseInt() ?? -1;
            End4 = values.GetValueOrDefault("end4")?.ParseInt() ?? -1;
            Start5 = values.GetValueOrDefault("start5")?.ParseInt() ?? -1;
            End5 = values.GetValueOrDefault("end5")?.ParseInt() ?? -1;
            Start6 = values.GetValueOrDefault("start6")?.ParseInt() ?? -1;
            End6 = values.GetValueOrDefault("end6")?.ParseInt() ?? -1;
        }
    }
}
