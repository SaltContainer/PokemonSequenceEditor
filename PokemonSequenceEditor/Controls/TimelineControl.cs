using PokemonSequenceEditor.Models.Editor;

namespace PokemonSequenceEditor.Controls
{
    public partial class TimelineControl : TableLayoutPanel
    {
        private List<TimelineGroupControl> groupControls = [];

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

            InitializeTimelineFields();
        }

        private void InitializeTimelineFields()
        {
            SuspendLayout();
            RowCount = 0;
            ColumnCount = 1;
            GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            AutoScroll = true;
            Padding = new Padding(Padding.Left, Padding.Top, 1, Padding.Bottom);
            ResumeLayout(false);
        }

        public void AddGroup(EditorSequenceFileGroup group)
        {
            var groupControl = new TimelineGroupControl(group, groupControls.Count);
            groupControls.Add(groupControl);
            Controls.Add(groupControl);
        }

        private void RecreateControls()
        {
            foreach (var control in groupControls)
            {
                control.Dispose();
                Controls.Remove(control);
            }

            groupControls.Clear();

            foreach (var group in _sequenceFile.Groups)
                AddGroup(group);
        }
    }
}
