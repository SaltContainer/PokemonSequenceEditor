using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.Old3DSoundPlayPokeVoice)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.Old3DSoundPlayPokeVoice)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.Orion3DSoundPlayPokeVoice)]
    public class Orion3DSoundPlayPokeVoice : EditorSequenceFileCommand
    {
        public override string Name => "Orion3DSoundPlayPokeVoice";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("trg")]
        [DefaultValue(SEQ_DEF_POS.SEQ_DEF_POS_DEF)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public SEQ_DEF_POS Trg { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("playType")]
        [DefaultValue(0)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public VOICE_TYPE PlayType { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("voiceName")]
        [DefaultValue("")]
        [CommandParameterByteSize(8)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 2)]
        public string VoiceName { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("IsPinch")]
        [DefaultValue(false)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 3)]
        public bool IsPinch { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("isGPoke")]
        [DefaultValue(false)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 4)]
        public bool IsGPoke { get; set; }

        public Orion3DSoundPlayPokeVoice(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
