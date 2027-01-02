using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.SoundCtrlPitch)]
    public class CitraSoundCtrlPitch : EditorSequenceFileCommand
    {
        public override string Name => "CitraSoundCtrlPitch";
        public override string Color => "";
        public override string Type => "";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("start_pitch")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public int StartPitch { get; set; }

        [ValidForFileType([SequenceFileType.SESD_SWSH])]
        [CommandValueName("end_pitch")]
        [DefaultValue(-1)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public int EndPitch { get; set; }

        public CitraSoundCtrlPitch(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) { }
    }
}
