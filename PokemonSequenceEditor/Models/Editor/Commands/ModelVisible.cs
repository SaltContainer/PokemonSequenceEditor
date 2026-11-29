using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelVisible;
        public override string Name => "ModelVisible";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public ModelVisible(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Visible = values.GetValueOrDefault("visible")?.ParseBool() ?? false;
        }
    }
}
