using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundDelete : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundDelete;
        public override string Name => "Old3DSoundDelete";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public Old3DSoundDelete(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
