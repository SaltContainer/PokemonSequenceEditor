using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.SoundPlaySe)]
    public class CitraSoundPlaySe : EditorSequenceFileCommand
    {
        public override string Name => "CitraSoundPlaySe";
        public override string Color => "";
        public override string Type => "";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("file")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(2)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public int File { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("category")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(2)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public int Category { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("player")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 2)]
        public int Player { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("volume")]
        [DefaultValue(127)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 3)]
        public int Volume { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("pan")]
        [DefaultValue(0)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 4)]
        public int Pan { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("pantype")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 5)]
        public int Pantype { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("pitch")]
        [DefaultValue(0)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 6)]
        public int Pitch { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("tempo")]
        [DefaultValue(127)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 7)]
        public int Tempo { get; set; }

        public CitraSoundPlaySe(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) { }
    }
}
