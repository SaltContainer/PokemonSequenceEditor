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

        public ModelReplaceTextureTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            TrTexType = (SEQ_DEF_TR_TEX?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            MatName = values.GetValueOrDefault("matName")?.ParseString() ?? string.Empty;
            TexNo = values.GetValueOrDefault("texNo")?.ParseInt() ?? -1;
        }
    }
}
