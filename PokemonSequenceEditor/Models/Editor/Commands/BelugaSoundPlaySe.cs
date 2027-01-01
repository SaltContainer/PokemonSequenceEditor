using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.BelugaSoundPlaySe)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.BelugaSoundPlaySe)]
    public class BelugaSoundPlaySe : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BelugaSoundPlaySe;
        public override string Name => "BelugaSoundPlaySe";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("event")]
        [DefaultValue("")]
		public string Event { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("is3d")]
        [DefaultValue(true)]
		public bool Is3d { get; set; }

        public BelugaSoundPlaySe(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
