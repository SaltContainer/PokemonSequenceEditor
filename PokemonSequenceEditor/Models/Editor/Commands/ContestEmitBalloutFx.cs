using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.ContestEmitBalloutFx)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.ContestEmitBalloutFx)]
    public class ContestEmitBalloutFx : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestEmitBalloutFx;
        public override string Name => "ContestEmitBalloutFx";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("index")]
        [DefaultValue(0)]
		public int Index { get; set; }

        public ContestEmitBalloutFx(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
