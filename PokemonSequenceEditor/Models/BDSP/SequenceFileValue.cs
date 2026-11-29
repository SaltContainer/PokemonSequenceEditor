using System.Globalization;
using System.Numerics;

namespace PokemonSequenceEditor.Models.BDSP
{
    public class SequenceFileValue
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

        public string Name { get; set; }
        public List<string> Values { get; set; }

        public string this[int index] => index >= Values.Count ? null : Values[index];

        public string ParseString() => this[0];

        public int? ParseInt()
        {
            if (int.TryParse(this[0], out int result))
                return result;
            else
                return null;
        }

        public Vector3? ParseVector3()
        {
            var x = float_Parse(this[0]);
            var y = float_Parse(this[1]);
            var z = float_Parse(this[2]);

            if (!x.HasValue || !y.HasValue || !z.HasValue)
                return null;

            return new Vector3(x.Value, y.Value, z.Value);
        }

        public float? ParseFloat() => float_Parse(this[0]);

        public bool? ParseBool()
        {
            if (int.TryParse(this[0], out int result))
                return result == 1;
            else
                return null;
        }

        public bool[] ParseBoolArray()
        {
            if (int.TryParse(this[0], out int result0) &&
                int.TryParse(this[1], out int result1) &&
                int.TryParse(this[2], out int result2))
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
            Values = [value];
        }

        public void SetValuesFrom(int value)
        {
            Values = [value.ToString()];
        }

        public void SetValuesFrom(Vector3 value)
        {
            Values = [float_Convert(value.X), float_Convert(value.Y), float_Convert(value.Z)];
        }

        public void SetValuesFrom(float value)
        {
            Values = [float_Convert(value)];
        }

        public void SetValuesFrom(bool value)
        {
            Values = [value ? "1" : "0"];
        }

        public void SetValuesFrom(bool[] value)
        {
            Values = [value[0] ? "1" : "0", value[1] ? "1" : "0", value[2] ? "1" : "0"];
        }

        private string float_Convert(float f)
        {
            return f.ToString("F6", Culture_US);
        }
    }
}
