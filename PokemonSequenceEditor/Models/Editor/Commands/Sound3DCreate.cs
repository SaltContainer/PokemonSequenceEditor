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

		public string Regist { get; set; }
		public bool IsVoice { get; set; }

        public Sound3DCreate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Regist = bdspCommand.Macro.GetValue("regist")?.ParseString() ?? string.Empty;
            IsVoice = bdspCommand.Macro.GetValue("isVoice")?.ParseBool() ?? false;
        }
    }
}
