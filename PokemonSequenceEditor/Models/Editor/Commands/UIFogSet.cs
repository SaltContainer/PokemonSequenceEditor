using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class UIFogSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.UIFogSet;
        public override string Name => "UIFogSet";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("param")]
		public SEQ_DEF_UI_FOG Param { get; set; }

        public UIFogSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Param = (SEQ_DEF_UI_FOG?)values.GetValueOrDefault("param")?.ParseInt() ?? 0;
        }
    }
}
