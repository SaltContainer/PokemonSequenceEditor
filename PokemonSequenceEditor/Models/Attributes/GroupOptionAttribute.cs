namespace PokemonSequenceEditor.Models.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class GroupOptionAttribute : Attribute
    {
        public Type GrpOptEnum { get; private set; }

        public GroupOptionAttribute(Type enumType)
        {
            GrpOptEnum = enumType;
        }
    }
}
