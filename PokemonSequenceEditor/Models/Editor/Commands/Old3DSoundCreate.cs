using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundCreate;
        public override string Name => "Old3DSoundCreate";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("regist")]
		public string Regist { get; set; }

        public Old3DSoundCreate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Regist = bdspCommand.Macro.GetValue("regist")?.ParseString() ?? string.Empty;
        }
    }
}
