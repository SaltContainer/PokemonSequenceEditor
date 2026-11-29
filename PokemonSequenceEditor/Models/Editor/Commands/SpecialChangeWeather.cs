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

        public SpecialChangeWeather(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            WeatherType = (SEQ_DEF_WEATHER?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
        }
    }
}
