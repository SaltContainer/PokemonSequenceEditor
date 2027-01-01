using PokemonSequenceEditor.Models.Editor;
using System.Globalization;
using System.Numerics;
using System.Text.Json.Serialization;

namespace PokemonSequenceEditor.Models.BDSP
{
    public abstract class BaseSequenceFileValue : ISequenceFileValue
    {
        private static CultureInfo culture_us;
        private static CultureInfo Culture_US
        {
            get
            {
                culture_us ??= CultureInfo.CreateSpecificCulture("en-us");
                return culture_us;
            }
        }

        [JsonPropertyOrder(0)]
        public string Name { get; set; }

        [JsonIgnore]
        public abstract List<string> ValueList { get; set; }

        public string ParseString() => ValueList[0];

        public int? ParseInt()
        {
            if (int.TryParse(ValueList[0], out int result))
                return result;
            else
                return null;
        }

        public Vector3? ParseVector3()
        {
            var x = float_Parse(ValueList[0]);
            var y = float_Parse(ValueList[1]);
            var z = float_Parse(ValueList[2]);

            if (!x.HasValue || !y.HasValue || !z.HasValue)
                return null;

            return new Vector3(x.Value, y.Value, z.Value);
        }

        public float? ParseFloat() => float_Parse(ValueList[0]);

        public bool? ParseBool()
        {
            if (int.TryParse(ValueList[0], out int result))
                return result == 1;
            else
                return null;
        }

        public bool[] ParseBoolArray()
        {
            if (int.TryParse(ValueList[0], out int result0) &&
                int.TryParse(ValueList[1], out int result1) &&
                int.TryParse(ValueList[2], out int result2))
                return [result0 == 1, result1 == 1, result2 == 1];
            else
                return null;
        }

        private float? float_Parse(string s)
        {
            if (float.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, Culture_US, out float result))
                return result;
            else
                return null;
        }

        public void SetValuesFrom(string value)
        {
            ValueList = [value];
        }

        public void SetValuesFrom(int value)
        {
            ValueList = [value.ToString()];
        }

        public void SetValuesFrom(Vector3 value)
        {
            ValueList = [float_Convert(value.X), float_Convert(value.Y), float_Convert(value.Z)];
        }

        public void SetValuesFrom(float value)
        {
            ValueList = [float_Convert(value)];
        }

        public void SetValuesFrom(bool value)
        {
            ValueList = [value ? "1" : "0"];
        }

        public void SetValuesFrom(bool[] value)
        {
            ValueList = [value[0] ? "1" : "0", value[1] ? "1" : "0", value[2] ? "1" : "0"];
        }

        private string float_Convert(float f)
        {
            return f.ToString("F6", Culture_US);
        }
    }
}
