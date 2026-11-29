using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialQuizResult : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialQuizResult;
        public override string Name => "SpecialQuizResult";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("type1")]
		public SEQ_DEF_FAIRY_QUIZ_TYPE Type1 { get; set; }
		[CommandValueName("result1")]
		public SEQ_DEF_FAIRY_QUIZ_RESULT Result1 { get; set; }
		[CommandValueName("type2")]
		public SEQ_DEF_FAIRY_QUIZ_TYPE Type2 { get; set; }
		[CommandValueName("result2")]
		public SEQ_DEF_FAIRY_QUIZ_RESULT Result2 { get; set; }
		[CommandValueName("type3")]
		public SEQ_DEF_FAIRY_QUIZ_TYPE Type3 { get; set; }
		[CommandValueName("result3")]
		public SEQ_DEF_FAIRY_QUIZ_RESULT Result3 { get; set; }

        public SpecialQuizResult(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Type1 = (SEQ_DEF_FAIRY_QUIZ_TYPE?)bdspCommand.Macro.GetValue("type1")?.ParseInt() ?? 0;
            Result1 = (SEQ_DEF_FAIRY_QUIZ_RESULT?)bdspCommand.Macro.GetValue("result1")?.ParseInt() ?? 0;
            Type2 = (SEQ_DEF_FAIRY_QUIZ_TYPE?)bdspCommand.Macro.GetValue("type2")?.ParseInt() ?? 0;
            Result2 = (SEQ_DEF_FAIRY_QUIZ_RESULT?)bdspCommand.Macro.GetValue("result2")?.ParseInt() ?? 0;
            Type3 = (SEQ_DEF_FAIRY_QUIZ_TYPE?)bdspCommand.Macro.GetValue("type3")?.ParseInt() ?? 0;
            Result3 = (SEQ_DEF_FAIRY_QUIZ_RESULT?)bdspCommand.Macro.GetValue("result3")?.ParseInt() ?? 0;
        }
    }
}
