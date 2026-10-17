using System.Globalization;
using System.Numerics;

namespace PokemonSequenceEditor.Models.BDSP
{
    public class SequenceFileValue
    {
        private static CultureInfo culture_us;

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
            culture_us ??= CultureInfo.CreateSpecificCulture("en-us");

            if (float.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, culture_us, out float result))
                return result;
            else
                return null;
        }
    }
}
