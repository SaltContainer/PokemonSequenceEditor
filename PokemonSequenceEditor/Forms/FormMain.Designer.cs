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
            btnLoad = new Button();
            lbTotal = new Label();
            btnSave = new Button();
            comboFileType = new ComboBox();
            lbFileType = new Label();
            SuspendLayout();
            // 
            // btnLoad
            // 
            btnLoad.AllowDrop = true;
            btnLoad.Location = new Point(12, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 55);
            btnLoad.TabIndex = 0;
            btnLoad.Text = "Load Sequence";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            btnLoad.DragDrop += btnLoad_DragDrop;
            btnLoad.DragEnter += btnLoad_DragEnter;
            // 
            // lbTotal
            // 
            lbTotal.AutoSize = true;
            lbTotal.Location = new Point(244, 43);
            lbTotal.Name = "lbTotal";
            lbTotal.Size = new Size(168, 15);
            lbTotal.TabIndex = 4;
            lbTotal.Text = "0 commands total, in 0 groups";
            // 
            // btnSave
            // 
            btnSave.AllowDrop = true;
            btnSave.Location = new Point(128, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 55);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save Sequence";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // comboFileType
            // 
            comboFileType.FormattingEnabled = true;
            comboFileType.Location = new Point(305, 12);
            comboFileType.Name = "comboFileType";
            comboFileType.Size = new Size(209, 23);
            comboFileType.TabIndex = 3;
            // 
            // lbFileType
            // 
            lbFileType.AutoSize = true;
            lbFileType.Location = new Point(244, 15);
            lbFileType.Name = "lbFileType";
            lbFileType.Size = new Size(55, 15);
            lbFileType.TabIndex = 2;
            lbFileType.Text = "File Type:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbFileType);
            Controls.Add(comboFileType);
            Controls.Add(btnSave);
            Controls.Add(lbTotal);
            Controls.Add(btnLoad);
            MinimumSize = new Size(816, 489);
            Name = "FormMain";
            Text = "Pokémon Sequence Editor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoad;
        private Label lbTotal;
        private Button btnSave;
        private ComboBox comboFileType;
        private Label lbFileType;
    }
}
