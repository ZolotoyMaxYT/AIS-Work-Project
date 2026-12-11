namespace View_WinForms.Forms
{
    partial class ModEditForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            AuthorInput = new TextBox();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            NameInput = new TextBox();
            DescriptionInput = new TextBox();
            TagsInput = new TextBox();
            versionInput1 = new View_WinForms.Controls.VersionInput();
            RankInput = new NumericUpDown();
            tableLayoutPanel2 = new TableLayoutPanel();
            button1 = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RankInput).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20.5357151F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.46429F));
            tableLayoutPanel1.Controls.Add(AuthorInput, 1, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 2);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(label5, 0, 4);
            tableLayoutPanel1.Controls.Add(label6, 0, 5);
            tableLayoutPanel1.Controls.Add(NameInput, 1, 0);
            tableLayoutPanel1.Controls.Add(DescriptionInput, 1, 2);
            tableLayoutPanel1.Controls.Add(TagsInput, 1, 5);
            tableLayoutPanel1.Controls.Add(versionInput1, 1, 3);
            tableLayoutPanel1.Controls.Add(RankInput, 1, 4);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10.7267361F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10.7267361F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 27.2056866F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 13.4084206F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10.7267361F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 27.2056866F));
            tableLayoutPanel1.Size = new Size(550, 422);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // AuthorInput
            // 
            AuthorInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AuthorInput.BorderStyle = BorderStyle.FixedSingle;
            AuthorInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            AuthorInput.Location = new Point(115, 48);
            AuthorInput.Name = "AuthorInput";
            AuthorInput.Size = new Size(432, 29);
            AuthorInput.TabIndex = 7;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(3, 45);
            label3.Name = "label3";
            label3.Size = new Size(106, 45);
            label3.TabIndex = 2;
            label3.Text = "Author";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(106, 45);
            label1.TabIndex = 0;
            label1.Text = "Name";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(3, 90);
            label2.Name = "label2";
            label2.Size = new Size(106, 114);
            label2.TabIndex = 1;
            label2.Text = "Description";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(3, 204);
            label4.Name = "label4";
            label4.Size = new Size(106, 56);
            label4.TabIndex = 3;
            label4.Text = "Version";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(3, 260);
            label5.Name = "label5";
            label5.Size = new Size(106, 45);
            label5.TabIndex = 4;
            label5.Text = "Rank";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(3, 305);
            label6.Name = "label6";
            label6.Size = new Size(106, 117);
            label6.TabIndex = 5;
            label6.Text = "Tags";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // NameInput
            // 
            NameInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            NameInput.BorderStyle = BorderStyle.FixedSingle;
            NameInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            NameInput.Location = new Point(115, 3);
            NameInput.Name = "NameInput";
            NameInput.Size = new Size(432, 29);
            NameInput.TabIndex = 6;
            // 
            // DescriptionInput
            // 
            DescriptionInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DescriptionInput.BorderStyle = BorderStyle.FixedSingle;
            DescriptionInput.Location = new Point(115, 93);
            DescriptionInput.Multiline = true;
            DescriptionInput.Name = "DescriptionInput";
            DescriptionInput.ScrollBars = ScrollBars.Both;
            DescriptionInput.Size = new Size(432, 108);
            DescriptionInput.TabIndex = 8;
            // 
            // TagsInput
            // 
            TagsInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TagsInput.BorderStyle = BorderStyle.FixedSingle;
            TagsInput.Location = new Point(115, 308);
            TagsInput.Multiline = true;
            TagsInput.Name = "TagsInput";
            TagsInput.ScrollBars = ScrollBars.Both;
            TagsInput.Size = new Size(432, 111);
            TagsInput.TabIndex = 9;
            // 
            // versionInput1
            // 
            versionInput1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            versionInput1.Location = new Point(115, 207);
            versionInput1.Name = "versionInput1";
            versionInput1.Size = new Size(432, 50);
            versionInput1.TabIndex = 10;
            // 
            // RankInput
            // 
            RankInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            RankInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            RankInput.Location = new Point(115, 263);
            RankInput.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            RankInput.Name = "RankInput";
            RankInput.Size = new Size(432, 29);
            RankInput.TabIndex = 11;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel1, 0, 0);
            tableLayoutPanel2.Controls.Add(button1, 0, 1);
            tableLayoutPanel2.Location = new Point(12, 12);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 90.04425F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 9.955752F));
            tableLayoutPanel2.Size = new Size(550, 469);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = SystemColors.ButtonHighlight;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(3, 425);
            button1.Name = "button1";
            button1.Size = new Size(544, 41);
            button1.TabIndex = 1;
            button1.Text = "OK";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // ModEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(574, 493);
            Controls.Add(tableLayoutPanel2);
            Name = "ModEditForm";
            Text = "ModEditForm";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RankInput).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox AuthorInput;
        private TextBox NameInput;
        private TextBox DescriptionInput;
        private TableLayoutPanel tableLayoutPanel2;
        private Button button1;
        private TextBox TagsInput;
        private Controls.VersionInput versionInput1;
        private NumericUpDown RankInput;
    }
}