namespace View_WinForms.Forms
{
    partial class ModCreateForm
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
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            IdInput = new TextBox();
            label6 = new Label();
            TagsInput = new TextBox();
            label5 = new Label();
            RankInput = new NumericUpDown();
            label4 = new Label();
            versionInput1 = new View_WinForms.Controls.VersionInput();
            label2 = new Label();
            DescriptionInput = new TextBox();
            label3 = new Label();
            AuthorInput = new TextBox();
            label1 = new Label();
            NameInput = new TextBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            versionInput2 = new View_WinForms.Controls.VersionInput();
            versionInput3 = new View_WinForms.Controls.VersionInput();
            TypeInput = new ComboBox();
            button1 = new Button();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RankInput).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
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
            tableLayoutPanel2.Size = new Size(905, 563);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20.5357151F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.46429F));
            tableLayoutPanel1.Controls.Add(label9, 0, 7);
            tableLayoutPanel1.Controls.Add(label8, 0, 5);
            tableLayoutPanel1.Controls.Add(label7, 0, 0);
            tableLayoutPanel1.Controls.Add(IdInput, 1, 0);
            tableLayoutPanel1.Controls.Add(label6, 0, 8);
            tableLayoutPanel1.Controls.Add(TagsInput, 1, 8);
            tableLayoutPanel1.Controls.Add(label5, 0, 6);
            tableLayoutPanel1.Controls.Add(RankInput, 1, 6);
            tableLayoutPanel1.Controls.Add(label4, 0, 4);
            tableLayoutPanel1.Controls.Add(versionInput1, 1, 4);
            tableLayoutPanel1.Controls.Add(label2, 0, 3);
            tableLayoutPanel1.Controls.Add(DescriptionInput, 1, 3);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(AuthorInput, 1, 2);
            tableLayoutPanel1.Controls.Add(label1, 0, 1);
            tableLayoutPanel1.Controls.Add(NameInput, 1, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 1, 5);
            tableLayoutPanel1.Controls.Add(TypeInput, 1, 7);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 9;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.620689F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.620689F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.620689F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 17.2413788F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 11.2068968F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 11.2068968F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.620689F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.620689F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 17.2413788F));
            tableLayoutPanel1.Size = new Size(905, 506);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Location = new Point(3, 371);
            label9.Name = "label9";
            label9.Size = new Size(179, 43);
            label9.TabIndex = 16;
            label9.Text = "Type";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Location = new Point(3, 272);
            label8.Name = "label8";
            label8.Size = new Size(179, 56);
            label8.TabIndex = 14;
            label8.Text = "Minecraft Version";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Location = new Point(3, 0);
            label7.Name = "label7";
            label7.Size = new Size(179, 43);
            label7.TabIndex = 12;
            label7.Text = "Id";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // IdInput
            // 
            IdInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            IdInput.BorderStyle = BorderStyle.FixedSingle;
            IdInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IdInput.Location = new Point(188, 3);
            IdInput.Name = "IdInput";
            IdInput.Size = new Size(714, 29);
            IdInput.TabIndex = 13;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(3, 414);
            label6.Name = "label6";
            label6.Size = new Size(179, 92);
            label6.TabIndex = 5;
            label6.Text = "Tags";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TagsInput
            // 
            TagsInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TagsInput.BorderStyle = BorderStyle.FixedSingle;
            TagsInput.Location = new Point(188, 417);
            TagsInput.Multiline = true;
            TagsInput.Name = "TagsInput";
            TagsInput.ScrollBars = ScrollBars.Both;
            TagsInput.Size = new Size(714, 86);
            TagsInput.TabIndex = 9;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(3, 328);
            label5.Name = "label5";
            label5.Size = new Size(179, 43);
            label5.TabIndex = 4;
            label5.Text = "Rank";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RankInput
            // 
            RankInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            RankInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            RankInput.Location = new Point(188, 331);
            RankInput.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            RankInput.Name = "RankInput";
            RankInput.Size = new Size(714, 29);
            RankInput.TabIndex = 11;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(3, 216);
            label4.Name = "label4";
            label4.Size = new Size(179, 56);
            label4.TabIndex = 3;
            label4.Text = "Version";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // versionInput1
            // 
            versionInput1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            versionInput1.Location = new Point(188, 219);
            versionInput1.Name = "versionInput1";
            versionInput1.Size = new Size(714, 50);
            versionInput1.TabIndex = 10;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(3, 129);
            label2.Name = "label2";
            label2.Size = new Size(179, 87);
            label2.TabIndex = 1;
            label2.Text = "Description";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DescriptionInput
            // 
            DescriptionInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DescriptionInput.BorderStyle = BorderStyle.FixedSingle;
            DescriptionInput.Location = new Point(188, 132);
            DescriptionInput.Multiline = true;
            DescriptionInput.Name = "DescriptionInput";
            DescriptionInput.ScrollBars = ScrollBars.Both;
            DescriptionInput.Size = new Size(714, 81);
            DescriptionInput.TabIndex = 8;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(3, 86);
            label3.Name = "label3";
            label3.Size = new Size(179, 43);
            label3.TabIndex = 2;
            label3.Text = "Author";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AuthorInput
            // 
            AuthorInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AuthorInput.BorderStyle = BorderStyle.FixedSingle;
            AuthorInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            AuthorInput.Location = new Point(188, 89);
            AuthorInput.Name = "AuthorInput";
            AuthorInput.Size = new Size(714, 29);
            AuthorInput.TabIndex = 7;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(3, 43);
            label1.Name = "label1";
            label1.Size = new Size(179, 43);
            label1.TabIndex = 0;
            label1.Text = "Name";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // NameInput
            // 
            NameInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            NameInput.BorderStyle = BorderStyle.FixedSingle;
            NameInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            NameInput.Location = new Point(188, 46);
            NameInput.Name = "NameInput";
            NameInput.Size = new Size(714, 29);
            NameInput.TabIndex = 6;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(versionInput2, 0, 0);
            tableLayoutPanel3.Controls.Add(versionInput3, 1, 0);
            tableLayoutPanel3.Location = new Point(185, 272);
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(720, 56);
            tableLayoutPanel3.TabIndex = 15;
            // 
            // versionInput2
            // 
            versionInput2.Location = new Point(3, 3);
            versionInput2.Name = "versionInput2";
            versionInput2.Size = new Size(354, 46);
            versionInput2.TabIndex = 0;
            // 
            // versionInput3
            // 
            versionInput3.Location = new Point(363, 3);
            versionInput3.Name = "versionInput3";
            versionInput3.Size = new Size(354, 46);
            versionInput3.TabIndex = 1;
            // 
            // TypeInput
            // 
            TypeInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TypeInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            TypeInput.FormattingEnabled = true;
            TypeInput.Items.AddRange(new object[] { "Java mod", "Bedrock mod" });
            TypeInput.Location = new Point(188, 374);
            TypeInput.Name = "TypeInput";
            TypeInput.Size = new Size(714, 29);
            TypeInput.TabIndex = 17;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = SystemColors.ButtonHighlight;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ImageAlign = ContentAlignment.BottomRight;
            button1.Location = new Point(3, 509);
            button1.Name = "button1";
            button1.Size = new Size(899, 51);
            button1.TabIndex = 1;
            button1.Text = "OK";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // ModCreateForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(929, 587);
            Controls.Add(tableLayoutPanel2);
            Name = "ModCreateForm";
            Text = "ModCreateForm";
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RankInput).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox AuthorInput;
        private Label label3;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox NameInput;
        private TextBox DescriptionInput;
        private TextBox TagsInput;
        private Controls.VersionInput versionInput1;
        private NumericUpDown RankInput;
        private Button button1;
        private Label label9;
        private Label label8;
        private Label label7;
        private TextBox IdInput;
        private TableLayoutPanel tableLayoutPanel3;
        private Controls.VersionInput versionInput2;
        private Controls.VersionInput versionInput3;
        private ComboBox TypeInput;
    }
}