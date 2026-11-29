using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("file")]
		public string File { get; set; }
		[CommandValueName("matName")]
		public string MatName { get; set; }
		[CommandValueName("texNo")]
		public int TexNo { get; set; }

        public ModelReplaceTexture(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            File = values.GetValueOrDefault("file")?.ParseString() ?? string.Empty;
            MatName = values.GetValueOrDefault("matName")?.ParseString() ?? string.Empty;
            TexNo = values.GetValueOrDefault("texNo")?.ParseInt() ?? -1;
        }
    }
}
