using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPlaySE : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPlaySE;
        public override string Name => "ContestPlaySE";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("seID")]
		public int SeID { get; set; }

        public ContestPlaySE(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            SeID = bdspCommand.Macro.GetValue("seID")?.ParseInt() ?? 0;
        }
    }
}
