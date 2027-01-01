using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.SpecialFieldEffectCreate)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.SpecialFieldEffectCreate)]
    public class SpecialFieldEffectCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialFieldEffectCreate;
        public override string Name => "SpecialFieldEffectCreate";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadGroundParticle";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("type")]
        [DefaultValue(0)]
		public SEQ_DEF_FWAZA_TYPE WazaType { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("ofs")]
        [DefaultValue(new float[] {0.0f, 0.0f, 0.0f})]
		public Vector3 Ofs { get; set; }

        public SpecialFieldEffectCreate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
