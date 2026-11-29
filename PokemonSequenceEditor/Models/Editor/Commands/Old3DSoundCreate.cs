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

        public Old3DSoundCreate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Regist = values.GetValueOrDefault("regist")?.ParseString() ?? string.Empty;
        }
    }
}
