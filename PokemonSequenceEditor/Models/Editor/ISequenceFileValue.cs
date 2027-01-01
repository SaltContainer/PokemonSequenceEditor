using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor
{
    public interface ISequenceFileValue
    {
        string Name { get; set; }

        string ParseString();
        int? ParseInt();
        Vector3? ParseVector3();
        float? ParseFloat();
        bool? ParseBool();
        bool[] ParseBoolArray();

        void SetValuesFrom(string value);
        void SetValuesFrom(int value);
        void SetValuesFrom(Vector3 value);
        void SetValuesFrom(float value);
        void SetValuesFrom(bool value);
        void SetValuesFrom(bool[] value);
    }
}
