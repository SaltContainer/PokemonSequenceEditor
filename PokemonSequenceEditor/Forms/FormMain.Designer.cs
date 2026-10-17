namespace PokemonSequenceEditor.Forms
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            panelTimeline = new Panel();
            SuspendLayout();
            // 
            // button1
            // 
            button1.AllowDrop = true;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(110, 55);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.DragDrop += button1_DragDrop;
            button1.DragEnter += button1_DragEnter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(128, 12);
            label1.Name = "label1";
            label1.Size = new Size(168, 15);
            label1.TabIndex = 1;
            label1.Text = "0 commands total, in 0 groups";
            // 
            // panelTimeline
            // 
            panelTimeline.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelTimeline.AutoScroll = true;
            panelTimeline.BackColor = SystemColors.ControlLight;
            panelTimeline.Location = new Point(12, 73);
            panelTimeline.Name = "panelTimeline";
            panelTimeline.Size = new Size(776, 365);
            panelTimeline.TabIndex = 2;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelTimeline);
            Controls.Add(label1);
            Controls.Add(button1);
            MinimumSize = new Size(816, 489);
            Name = "FormMain";
            Text = "Pokémon Sequence Editor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Panel panelTimeline;
    }
}
