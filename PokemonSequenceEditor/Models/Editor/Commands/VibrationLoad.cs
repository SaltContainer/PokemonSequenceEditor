using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.VibrationLoad)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.VibrationLoad)]
    public class VibrationLoad : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.VibrationLoad;
        public override string Name => "VibrationLoad";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadVibration";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("hash")]
        [DefaultValue("")]
		public string Hash { get; set; }

        public VibrationLoad(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
