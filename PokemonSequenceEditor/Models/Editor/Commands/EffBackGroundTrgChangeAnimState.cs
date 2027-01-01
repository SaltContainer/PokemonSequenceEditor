using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.EffBackGroundTrgChangeAnimState)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.EffBackGroundTrgChangeAnimState)]
    public class EffBackGroundTrgChangeAnimState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffBackGroundTrgChangeAnimState;
        public override string Name => "EffBackGroundTrgChangeAnimState";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("target")]
        [DefaultValue("")]
		public string Target { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("state")]
        [DefaultValue("")]
		public string State { get; set; }

        public EffBackGroundTrgChangeAnimState(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
