using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialSyncDemoFade : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialSyncDemoFade;
        public override string Name => "SpecialSyncDemoFade";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public SpecialSyncDemoFade(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
