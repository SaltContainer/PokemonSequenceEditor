using PokemonSequenceEditor.Controls;
using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Forms
{
    public partial class FormGroupEditor : Form
    {
        private EditorSequenceFileGroup _group;
        private Color _bgcolor;
        private Color _color;

        private List<GroupOptionControl> _optControls = [];

        public FormGroupEditor(EditorSequenceFileGroup group)
        {
            InitializeComponent();

            _group = group;

            SetStyle(ControlStyles.ResizeRedraw, true);

            InitializeFormFields(group);
            InitializeGroupFields(group);

            InitializeGroupOption(group);
        }

        private void InitializeFormFields(EditorSequenceFileGroup group)
        {
            Text = $"{group.Name} Group Editor";
            DialogResult = DialogResult.Cancel;
        }

        private void InitializeGroupFields(EditorSequenceFileGroup group)
        {
            txtName.Text = group.Name;
            numGroupNo.Value = group.GrpNo;
            numIsOpen.Value = group.IsOpen;
            numGroupDebug.Value = group.GrpDebug;
            _bgcolor = Color.FromArgb(group.BgColR, group.BgColG, group.BgColB);
            _color = Color.FromArgb(group.ColR, group.ColG, group.ColB);
            txtGroupOption.Text = group.GrpOption;
        }

        private void InitializeGroupOption(EditorSequenceFileGroup group)
        {
            SuspendLayout();
            panelGroupOptions.RowCount = 0;
            panelGroupOptions.ColumnCount = 1;
            panelGroupOptions.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            panelGroupOptions.AutoScroll = true;
            panelGroupOptions.Padding = new Padding(Padding.Left, Padding.Top, 1, Padding.Bottom);
            panelGroupOptions.RowStyles.Clear();
            panelGroupOptions.ColumnStyles.Clear();

            var opts = typeof(GRP_OPT).GetEnumValues().Cast<GRP_OPT>();
            foreach (var opt in opts)
            {
                var control = new GroupOptionControl(opt, group.GetValueOfGroupOption(opt));
                _optControls.Add(control);
                panelGroupOptions.Controls.Add(control);
            }

            ResumeLayout(false);
        }

        private void btnBgColor_Click(object sender, EventArgs e)
        {
            var colorDialog = new ColorDialog();
            colorDialog.Color = _bgcolor;

            if (colorDialog.ShowDialog() == DialogResult.OK)
                _bgcolor = colorDialog.Color;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            var colorDialog = new ColorDialog();
            colorDialog.Color = _color;

            if (colorDialog.ShowDialog() == DialogResult.OK)
                _color = colorDialog.Color;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _group.Name = txtName.Text;
            _group.GrpNo = (int)numGroupNo.Value;
            _group.IsOpen = (int)numIsOpen.Value;
            _group.GrpDebug = (int)numGroupDebug.Value;
            _group.BgColR = _bgcolor.R;
            _group.BgColG = _bgcolor.G;
            _group.BgColB = _bgcolor.B;
            _group.ColR = _color.R;
            _group.ColG = _color.G;
            _group.ColB = _color.B;
            _group.GrpOption = txtGroupOption.Text;

            _group.GroupOption = _optControls.Select(o => new EditorSequenceFileGroupOption()
            {
                Option = o.Opt,
                Value = o.GetEnumValue()
            }).ToList();

            DialogResult = DialogResult.OK;
        }
    }
}
