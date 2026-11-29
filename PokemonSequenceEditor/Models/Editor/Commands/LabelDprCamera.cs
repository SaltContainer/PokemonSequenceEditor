using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDprCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDprCamera;
        public override string Name => "LabelDprCamera";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDprCamera(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
