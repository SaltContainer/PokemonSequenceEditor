using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffCascadeLevelSetModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffCascadeLevelSetModel;
        public override string Name => "EffCascadeLevelSetModel";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("grpNo")]
		public int GrpNo { get; set; }
		[CommandValueName("level")]
		public int Level { get; set; }

        public EffCascadeLevelSetModel(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            GrpNo = values.GetValueOrDefault("grpNo")?.ParseInt() ?? -1;
            Level = values.GetValueOrDefault("level")?.ParseInt() ?? 2;
        }
    }
}
