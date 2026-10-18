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

		public int GrpNo { get; set; }
		public int Level { get; set; }

        public EffCascadeLevelSetModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            GrpNo = bdspCommand.Macro.GetValue("grpNo")?.ParseInt() ?? -1;
            Level = bdspCommand.Macro.GetValue("level")?.ParseInt() ?? 2;
        }
    }
}
