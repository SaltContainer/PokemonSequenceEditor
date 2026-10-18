using PokemonSequenceEditor.Models.Editor;

namespace PokemonSequenceEditor.Controls
{
    public partial class TimelineGroupControl : Control
    {
        public EditorSequenceFileGroup Group { get; private set; }

        public TimelineGroupControl(EditorSequenceFileGroup group)
        {
            InitializeComponent();

            Group = group;

            Name = $"tlgrp{Group.Name}";
            BackColor = Color.FromArgb(Group.BgColR, Group.BgColG, Group.BgColB);
            TabIndex = Group.GrpNo;

            UpdateSize();
        }

        private void UpdateSize()
        {
            Size = new Size(Group.MaximumEndFrame - Group.MinimumStartFrame, 10);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Rectangle rect = this.ClientRectangle;

            rect.Width -= 1;
            rect.Height -= 1;

            pe.Graphics.DrawRectangle(new Pen(BackColor), rect);
        }
    }
}
