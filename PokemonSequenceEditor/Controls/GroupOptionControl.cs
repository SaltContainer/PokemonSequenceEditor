using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Utils;
using System.Reflection;

namespace PokemonSequenceEditor.Controls
{
    public partial class GroupOptionControl : UserControl
    {
        private GRP_OPT _opt;
        private Type _groupOptionType;

        public GRP_OPT Opt => _opt;

        public GroupOptionControl(GRP_OPT option, int value)
        {
            InitializeComponent();

            _opt = option;

            SetStyle(ControlStyles.ResizeRedraw, true);

            InitializeGroupOptionFields(option, value);
        }

        private void InitializeGroupOptionFields(GRP_OPT option, int value)
        {
            SuspendLayout();
            Name = $"grpopt{option.ToString()}";
            TabIndex = (int)option;
            Size = Constants.GroupEditor.OptionFullSize;
            Dock = DockStyle.Fill;

            var fieldInfo = typeof(GRP_OPT).GetFields(BindingFlags.Public | BindingFlags.Static).First(f => f.Name == option.ToString());
            var attribute = fieldInfo.GetCustomAttribute<GroupOptionAttribute>();
            _groupOptionType = attribute.GrpOptEnum;

            lbName.Text = $"{option.ToString()}:";

            comboValue.Items.Add("(other)");
            comboValue.Items.AddRange(_groupOptionType.GetEnumNames());
            if (_groupOptionType.IsEnumDefined(value))
                comboValue.SelectedItem = _groupOptionType.GetEnumName(value);
            else
                comboValue.SelectedIndex = 0;
            comboValue.SelectedIndexChanged += comboValue_SelectedIndexChanged;

            numValue.Minimum = int.MinValue;
            numValue.Maximum = int.MaxValue;
            numValue.Value = value;
            numValue.Enabled = comboValue.SelectedIndex == 0;
            ResumeLayout(false);
        }

        public int GetEnumValue()
        {
            if (comboValue.SelectedIndex == 0)
                return (int)numValue.Value;
            else
                return (int)_groupOptionType.GetEnumValues().GetValue(comboValue.SelectedIndex - 1);
        }

        private void comboValue_SelectedIndexChanged(object sender, EventArgs e)
        {
            var comboBox = sender as ComboBox;
            numValue.Enabled = comboBox.SelectedIndex == 0;
        }
    }
}
