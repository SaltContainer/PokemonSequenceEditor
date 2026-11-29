using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TestSpecialCommand : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TestSpecialCommand;
        public override string Name => "TestSpecialCommand";
        public override string Color => "Black";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("valType")]
		public int ValType { get; set; }
		[CommandValueName("valInt")]
		public int ValInt { get; set; }
		[CommandValueName("valVec")]
		public Vector3 ValVec { get; set; }

        public TestSpecialCommand(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            ValType = values.GetValueOrDefault("valType")?.ParseInt() ?? -1;
            ValInt = values.GetValueOrDefault("valInt")?.ParseInt() ?? -1;
            ValVec = values.GetValueOrDefault("ValVec")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
