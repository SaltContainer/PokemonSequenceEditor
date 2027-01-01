using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.ContestModelChangeAnimationState)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.ContestModelChangeAnimationState)]
    public class ContestModelChangeAnimationState : EditorSequenceFileCommand
    {
        public override BDSPCommandNo CommandNo => BDSPCommandNo.ContestModelChangeAnimationState;
        public override string Name => "ContestModelChangeAnimationState";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("state")]
        [DefaultValue("")]
		public string State { get; set; }

        public ContestModelChangeAnimationState(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
