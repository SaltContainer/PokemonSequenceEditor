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

        public TestSpecialCommand(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            ValType = bdspCommand.Macro.GetValue("valType")?.ParseInt() ?? -1;
            ValInt = bdspCommand.Macro.GetValue("valInt")?.ParseInt() ?? -1;
            ValVec = bdspCommand.Macro.GetValue("ValVec")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
