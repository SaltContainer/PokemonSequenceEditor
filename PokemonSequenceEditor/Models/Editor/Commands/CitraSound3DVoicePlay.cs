using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.Sound3DVoicePlay)]
    public class CitraSound3DVoicePlay : EditorSequenceFileCommand
    {
        public override string Name => "CitraSound3DVoicePlay";
        public override string Color => "";
        public override string Type => "";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("trg")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public int Trg { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("volume")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public int Volume { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("pitch")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 2)]
        public int Pitch { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("IsPinch")]
        [DefaultValue(false)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 3)]
        public bool IsPinch { get; set; }

        public CitraSound3DVoicePlay(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) { }
    }
}
