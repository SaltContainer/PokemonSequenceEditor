using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonVisibleOther : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonVisibleOther;
        public override string Name => "DprPokemonVisibleOther";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public int Trg { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public DprPokemonVisibleOther(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Visible = values.GetValueOrDefault("visible")?.ParseBool() ?? false;
        }
    }
}
