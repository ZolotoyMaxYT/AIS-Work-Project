namespace View_WinForms
{
    partial class EditModForm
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
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            TagsInput = new TextBox();
            AuthorInput = new TextBox();
            NameInput = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            RankInput = new NumericUpDown();
            DescriptionInput = new TextBox();
            IDText = new Label();
            TypeText = new Label();
            UpdateButton = new Button();
            versionInput1 = new VersionInput();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RankInput).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(tableLayoutPanel1, 0, 0);
            tableLayoutPanel3.Controls.Add(UpdateButton, 0, 1);
            tableLayoutPanel3.Location = new Point(12, 12);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel3.Size = new Size(454, 517);
            tableLayoutPanel3.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(TagsInput, 1, 7);
            tableLayoutPanel1.Controls.Add(AuthorInput, 1, 2);
            tableLayoutPanel1.Controls.Add(NameInput, 1, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(label5, 0, 4);
            tableLayoutPanel1.Controls.Add(label6, 0, 5);
            tableLayoutPanel1.Controls.Add(label7, 0, 6);
            tableLayoutPanel1.Controls.Add(label8, 0, 7);
            tableLayoutPanel1.Controls.Add(RankInput, 1, 6);
            tableLayoutPanel1.Controls.Add(DescriptionInput, 1, 3);
            tableLayoutPanel1.Controls.Add(IDText, 1, 0);
            tableLayoutPanel1.Controls.Add(TypeText, 1, 5);
            tableLayoutPanel1.Controls.Add(versionInput1, 1, 4);
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 8;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(448, 481);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // TagsInput
            // 
            TagsInput.AcceptsReturn = true;
            TagsInput.AcceptsTab = true;
            TagsInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TagsInput.Location = new Point(83, 346);
            TagsInput.Multiline = true;
            TagsInput.Name = "TagsInput";
            TagsInput.ScrollBars = ScrollBars.Both;
            TagsInput.Size = new Size(362, 132);
            TagsInput.TabIndex = 15;
            // 
            // AuthorInput
            // 
            AuthorInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AuthorInput.Location = new Point(83, 63);
            AuthorInput.Name = "AuthorInput";
            AuthorInput.Size = new Size(362, 23);
            AuthorInput.TabIndex = 10;
            // 
            // NameInput
            // 
            NameInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            NameInput.Location = new Point(83, 33);
            NameInput.Name = "NameInput";
            NameInput.Size = new Size(362, 23);
            NameInput.TabIndex = 9;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(74, 30);
            label1.TabIndex = 0;
            label1.Text = "ID";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(3, 30);
            label2.Name = "label2";
            label2.Size = new Size(74, 30);
            label2.TabIndex = 1;
            label2.Text = "Name";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(3, 60);
            label3.Name = "label3";
            label3.Size = new Size(74, 30);
            label3.TabIndex = 2;
            label3.Text = "Author";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(3, 90);
            label4.Name = "label4";
            label4.Size = new Size(74, 138);
            label4.TabIndex = 3;
            label4.Text = "Description";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(3, 228);
            label5.Name = "label5";
            label5.Size = new Size(74, 55);
            label5.TabIndex = 4;
            label5.Text = "Version";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(3, 283);
            label6.Name = "label6";
            label6.Size = new Size(74, 30);
            label6.TabIndex = 5;
            label6.Text = "Type";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Location = new Point(3, 313);
            label7.Name = "label7";
            label7.Size = new Size(74, 30);
            label7.TabIndex = 6;
            label7.Text = "Rank";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Location = new Point(3, 343);
            label8.Name = "label8";
            label8.Size = new Size(74, 138);
            label8.TabIndex = 7;
            label8.Text = "Tags";
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // RankInput
            // 
            RankInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            RankInput.Location = new Point(83, 316);
            RankInput.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            RankInput.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
            RankInput.Name = "RankInput";
            RankInput.Size = new Size(362, 23);
            RankInput.TabIndex = 11;
            // 
            // DescriptionInput
            // 
            DescriptionInput.AcceptsReturn = true;
            DescriptionInput.AcceptsTab = true;
            DescriptionInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DescriptionInput.Location = new Point(83, 93);
            DescriptionInput.Multiline = true;
            DescriptionInput.Name = "DescriptionInput";
            DescriptionInput.ScrollBars = ScrollBars.Both;
            DescriptionInput.Size = new Size(362, 132);
            DescriptionInput.TabIndex = 14;
            // 
            // IDText
            // 
            IDText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            IDText.AutoSize = true;
            IDText.Location = new Point(83, 0);
            IDText.Name = "IDText";
            IDText.Size = new Size(362, 30);
            IDText.TabIndex = 16;
            IDText.Text = "label13";
            IDText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TypeText
            // 
            TypeText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TypeText.AutoSize = true;
            TypeText.Location = new Point(83, 283);
            TypeText.Name = "TypeText";
            TypeText.Size = new Size(362, 30);
            TypeText.TabIndex = 17;
            TypeText.Text = "label13";
            TypeText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UpdateButton
            // 
            UpdateButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UpdateButton.Location = new Point(0, 487);
            UpdateButton.Margin = new Padding(0);
            UpdateButton.Name = "UpdateButton";
            UpdateButton.Size = new Size(454, 30);
            UpdateButton.TabIndex = 1;
            UpdateButton.Text = "Update";
            UpdateButton.UseVisualStyleBackColor = true;
            UpdateButton.Click += UpdateButton_Click;
            // 
            // versionInput1
            // 
            versionInput1.Location = new Point(83, 231);
            versionInput1.Name = "versionInput1";
            versionInput1.Size = new Size(362, 46);
            versionInput1.TabIndex = 18;
            // 
            // EditModForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 541);
            Controls.Add(tableLayoutPanel3);
            Name = "EditModForm";
            Text = "Mod info";
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RankInput).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox TagsInput;
        private TextBox AuthorInput;
        private TextBox NameInput;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox IDInput;
        private NumericUpDown RankInput;
        private TextBox DescriptionInput;
        private Button UpdateButton;
        private Label IDText;
        private Label TypeText;
        private VersionInput versionInput1;
    }
}