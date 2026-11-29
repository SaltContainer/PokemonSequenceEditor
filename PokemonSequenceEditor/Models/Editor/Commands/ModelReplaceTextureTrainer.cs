using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelReplaceTextureTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelReplaceTextureTrainer;
        public override string Name => "ModelReplaceTextureTrainer";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("trTexType")]
		public SEQ_DEF_TR_TEX TrTexType { get; set; }
		[CommandValueName("matName")]
		public string MatName { get; set; }
		[CommandValueName("texNo")]
		public int TexNo { get; set; }

        public ModelReplaceTextureTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            TrTexType = (SEQ_DEF_TR_TEX?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            MatName = bdspCommand.Macro.GetValue("matName")?.ParseString() ?? string.Empty;
            TexNo = bdspCommand.Macro.GetValue("texNo")?.ParseInt() ?? -1;
        }
    }
}
