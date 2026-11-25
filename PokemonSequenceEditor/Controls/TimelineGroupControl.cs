using PokemonSequenceEditor.Forms;
using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Utils;

namespace PokemonSequenceEditor.Controls
{
    public partial class TimelineGroupControl : Control
    {
        private List<TimelineCommandControl> commandControls = [];
        private Label lbName;

        private EditorSequenceFileGroup _group;
        public EditorSequenceFileGroup Group
        {
            get => _group;
            set
            {
                _group = value;
                RecreateControls();
                Invalidate();
            }
        }

        public TimelineGroupControl(EditorSequenceFileGroup group, int index)
        {
            InitializeComponent();

            SetStyle(ControlStyles.ResizeRedraw, true);

            InitializeNameLabel(group, index);
            InitializeGroupFields(group, index);

            Group = group;
        }

        private void InitializeNameLabel(EditorSequenceFileGroup group, int index)
        {
            SuspendLayout();
            lbName = new Label();
            lbName.Name = "lbName";
            lbName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lbName.AutoSize = true;
            lbName.Location = new Point(Constants.Layout.GroupNamePadding.Left, Constants.Layout.GroupNamePadding.Top);
            lbName.Text = group.Name;
            lbName.BackColor = Color.Transparent;
            lbName.ForeColor = Color.FromArgb(group.ColR, group.ColG, group.ColB);
            lbName.MouseDoubleClick += TimelineGroupControl_MouseDoubleClick;
            Controls.Add(lbName);
            ResumeLayout(false);
        }

        private void InitializeGroupFields(EditorSequenceFileGroup group, int index)
        {
            SuspendLayout();
            Name = $"tlgrp{group.Name}";
            TabIndex = index;
            Size = new Size(100, Constants.Layout.GroupBorder.Top + Constants.Layout.GroupBorder.Bottom +
                                 Constants.Layout.GroupPadding.Top + Constants.Layout.GroupPadding.Bottom +
                                 group.Commands.Count * Constants.Layout.CommandSize.Height);
            Dock = DockStyle.Fill;
            ResumeLayout(false);
        }

        private void UpdateData(EditorSequenceFileGroup group)
        {
            lbName.Text = group.Name;
            lbName.ForeColor = Color.FromArgb(group.ColR, group.ColG, group.ColB);
        }

        public void AddCommand(EditorSequenceFileCommand command)
        {
            var commandControl = new TimelineCommandControl(command, commandControls.Count, this);
            commandControls.Add(commandControl);
            Controls.Add(commandControl);
        }

        private void RecreateControls()
        {
            foreach (var control in commandControls)
            {
                control.Dispose();
                Controls.Remove(control);
            }

            commandControls.Clear();

            foreach (var command in Group.Commands)
                AddCommand(command);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Rectangle rect = this.ClientRectangle;

            rect.Width -= 1;
            rect.Height -= 1;

            pe.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(Group.BgColR, Group.BgColG, Group.BgColB)), rect);

            rect.X += Constants.Layout.GroupBorder.Left;
            rect.Y += Constants.Layout.GroupBorder.Top;
            rect.Width -= (Constants.Layout.GroupBorder.Left + Constants.Layout.GroupBorder.Right);
            rect.Height -= (Constants.Layout.GroupBorder.Top + Constants.Layout.GroupBorder.Bottom);
            pe.Graphics.FillRectangle(new SolidBrush(SystemColors.ControlLight), rect);
        }

        private void TimelineGroupControl_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var form = new FormGroupEditor(_group);
            if (form.ShowDialog() == DialogResult.OK)
            {
                UpdateData(_group);
                Invalidate();
                lbName.Invalidate();
            }
        }
    }
}
