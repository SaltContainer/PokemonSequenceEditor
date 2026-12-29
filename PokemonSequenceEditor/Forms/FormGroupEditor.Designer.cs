namespace PokemonSequenceEditor.Forms
{
    partial class FormGroupEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            numGroupDebug = new NumericUpDown();
            lbGroupDebug = new Label();
            txtGroupOption = new TextBox();
            lbGroupOption = new Label();
            btnBgColor = new Button();
            lbBgColor = new Label();
            numGroupNo = new NumericUpDown();
            lbGroupNo = new Label();
            numIsOpen = new NumericUpDown();
            lbName = new Label();
            txtName = new TextBox();
            btnColor = new Button();
            lbColor = new Label();
            lbIsOpen = new Label();
            btnSave = new Button();
            panelGroupOptions = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)numGroupDebug).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGroupNo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numIsOpen).BeginInit();
            SuspendLayout();
            // 
            // numGroupDebug
            // 
            numGroupDebug.Location = new Point(109, 111);
            numGroupDebug.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numGroupDebug.Name = "numGroupDebug";
            numGroupDebug.Size = new Size(77, 23);
            numGroupDebug.TabIndex = 7;
            // 
            // lbGroupDebug
            // 
            lbGroupDebug.AutoSize = true;
            lbGroupDebug.Location = new Point(22, 113);
            lbGroupDebug.Name = "lbGroupDebug";
            lbGroupDebug.Size = new Size(81, 15);
            lbGroupDebug.TabIndex = 6;
            lbGroupDebug.Text = "Group Debug:";
            // 
            // txtGroupOption
            // 
            txtGroupOption.Location = new Point(109, 198);
            txtGroupOption.Name = "txtGroupOption";
            txtGroupOption.Size = new Size(463, 23);
            txtGroupOption.TabIndex = 13;
            // 
            // lbGroupOption
            // 
            lbGroupOption.AutoSize = true;
            lbGroupOption.Location = new Point(22, 201);
            lbGroupOption.Name = "lbGroupOption";
            lbGroupOption.Size = new Size(83, 15);
            lbGroupOption.TabIndex = 12;
            lbGroupOption.Text = "Group Option:";
            // 
            // btnBgColor
            // 
            btnBgColor.Location = new Point(109, 140);
            btnBgColor.Name = "btnBgColor";
            btnBgColor.Size = new Size(77, 23);
            btnBgColor.TabIndex = 9;
            btnBgColor.Text = "Select...";
            btnBgColor.UseVisualStyleBackColor = true;
            btnBgColor.Click += btnBgColor_Click;
            // 
            // lbBgColor
            // 
            lbBgColor.AutoSize = true;
            lbBgColor.Location = new Point(46, 144);
            lbBgColor.Name = "lbBgColor";
            lbBgColor.Size = new Size(57, 15);
            lbBgColor.TabIndex = 8;
            lbBgColor.Text = "BG Color:";
            // 
            // numGroupNo
            // 
            numGroupNo.Location = new Point(109, 53);
            numGroupNo.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numGroupNo.Name = "numGroupNo";
            numGroupNo.Size = new Size(77, 23);
            numGroupNo.TabIndex = 3;
            // 
            // lbGroupNo
            // 
            lbGroupNo.AutoSize = true;
            lbGroupNo.Location = new Point(37, 55);
            lbGroupNo.Name = "lbGroupNo";
            lbGroupNo.Size = new Size(65, 15);
            lbGroupNo.TabIndex = 2;
            lbGroupNo.Text = "Group No.:";
            // 
            // numIsOpen
            // 
            numIsOpen.Location = new Point(109, 82);
            numIsOpen.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numIsOpen.Name = "numIsOpen";
            numIsOpen.Size = new Size(77, 23);
            numIsOpen.TabIndex = 5;
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(61, 26);
            lbName.Name = "lbName";
            lbName.Size = new Size(42, 15);
            lbName.TabIndex = 0;
            lbName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(109, 23);
            txtName.Name = "txtName";
            txtName.Size = new Size(463, 23);
            txtName.TabIndex = 1;
            // 
            // btnColor
            // 
            btnColor.Location = new Point(109, 169);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(77, 23);
            btnColor.TabIndex = 11;
            btnColor.Text = "Select...";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // lbColor
            // 
            lbColor.AutoSize = true;
            lbColor.Location = new Point(64, 172);
            lbColor.Name = "lbColor";
            lbColor.Size = new Size(39, 15);
            lbColor.TabIndex = 10;
            lbColor.Text = "Color:";
            // 
            // lbIsOpen
            // 
            lbIsOpen.AutoSize = true;
            lbIsOpen.Location = new Point(53, 84);
            lbIsOpen.Name = "lbIsOpen";
            lbIsOpen.Size = new Size(50, 15);
            lbIsOpen.TabIndex = 4;
            lbIsOpen.Text = "Is Open:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 404);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(560, 34);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // panelGroupOptions
            // 
            panelGroupOptions.AutoScroll = true;
            panelGroupOptions.ColumnCount = 1;
            panelGroupOptions.ColumnStyles.Add(new ColumnStyle());
            panelGroupOptions.Location = new Point(12, 227);
            panelGroupOptions.Name = "panelGroupOptions";
            panelGroupOptions.RowCount = 1;
            panelGroupOptions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelGroupOptions.Size = new Size(560, 171);
            panelGroupOptions.TabIndex = 14;
            // 
            // FormGroupEditor
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 450);
            Controls.Add(panelGroupOptions);
            Controls.Add(btnSave);
            Controls.Add(txtGroupOption);
            Controls.Add(lbGroupOption);
            Controls.Add(btnColor);
            Controls.Add(lbColor);
            Controls.Add(btnBgColor);
            Controls.Add(lbBgColor);
            Controls.Add(numGroupDebug);
            Controls.Add(lbGroupDebug);
            Controls.Add(numIsOpen);
            Controls.Add(lbIsOpen);
            Controls.Add(numGroupNo);
            Controls.Add(lbGroupNo);
            Controls.Add(txtName);
            Controls.Add(lbName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MaximumSize = new Size(600, 489);
            MinimumSize = new Size(600, 489);
            Name = "FormGroupEditor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Group Editor";
            ((System.ComponentModel.ISupportInitialize)numGroupDebug).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGroupNo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numIsOpen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private NumericUpDown numGroupDebug;
        private Label lbGroupDebug;
        private TextBox txtGroupOption;
        private Label lbGroupOption;
        private Button btnBgColor;
        private Label lbBgColor;
        private NumericUpDown numGroupNo;
        private Label lbGroupNo;
        private NumericUpDown numIsOpen;
        private Label lbName;
        private TextBox txtName;
        private Button btnColor;
        private Label lbColor;
        private Label lbIsOpen;
        private Button btnSave;
        private TableLayoutPanel panelGroupOptions;
    }
}