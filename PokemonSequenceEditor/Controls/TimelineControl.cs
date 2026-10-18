using PokemonSequenceEditor.Models.Editor;

namespace PokemonSequenceEditor.Controls
{
    public partial class TimelineControl : Control
    {
        private int _frameLength = 300;
        public int FrameLength
        {
            get => _frameLength;
            set
            {
                _frameLength = value;
                Invalidate();
            }
        }

        private EditorSequenceFile _sequenceFile;
        public EditorSequenceFile SequenceFile
        {
            get => _sequenceFile;
            set
            {
                _sequenceFile = value;
                RecreateControls();
                Invalidate();
            }
        }

        public TimelineControl()
        {
            InitializeComponent();

            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        public void AddGroup(EditorSequenceFileGroup group)
        {
            var groupControl = new TimelineGroupControl(group);
            groupControl.Location = new Point(group.MinimumStartFrame, Controls.Count * 10);

            Controls.Add(groupControl);
        }

        private void RecreateControls()
        {
            // TODO: This is ugly as hell how do I fix
            var groupControls = new List<Control>(Controls.Cast<Control>());
            foreach (Control control in groupControls)
                control.Dispose();

            Controls.Clear();

            foreach (var group in _sequenceFile.Groups)
                AddGroup(group);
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
