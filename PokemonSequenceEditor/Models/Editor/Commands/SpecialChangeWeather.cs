using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialChangeWeather : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialChangeWeather;
        public override string Name => "SpecialChangeWeather";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("weatherType")]
		public SEQ_DEF_WEATHER WeatherType { get; set; }

        public SpecialChangeWeather(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            WeatherType = (SEQ_DEF_WEATHER?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
        }
    }
}
