using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class MessageWazaStart : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.MessageWazaStart;
        public override string Name => "MessageWazaStart";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public MessageWazaStart(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
