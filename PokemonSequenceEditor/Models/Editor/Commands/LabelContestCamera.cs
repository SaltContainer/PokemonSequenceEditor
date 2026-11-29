using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelContestCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelContestCamera;
        public override string Name => "LabelContestCamera";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelContestCamera(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
