using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelReplaceTexture : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelReplaceTexture;
        public override string Name => "ModelReplaceTexture";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public string File { get; set; }
		public string MatName { get; set; }
		public int TexNo { get; set; }

        public ModelReplaceTexture(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
            MatName = bdspCommand.Macro.GetValue("matName")?.ParseString() ?? string.Empty;
            TexNo = bdspCommand.Macro.GetValue("texNo")?.ParseInt() ?? -1;
        }
    }
}
