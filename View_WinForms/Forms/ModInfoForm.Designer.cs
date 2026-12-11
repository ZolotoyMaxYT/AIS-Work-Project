namespace View_WinForms.Forms
{
    partial class ModInfoForm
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
            TagsLabel = new TextBox();
            label8 = new Label();
            EditButton = new Button();
            DescriptionLabel = new TextBox();
            label7 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            label2 = new Label();
            label4 = new Label();
            label3 = new Label();
            label6 = new Label();
            AuthorLabel = new Label();
            TypeLabel = new Label();
            VersionLabel = new Label();
            RankLabel = new Label();
            tableLayoutPanel4 = new TableLayoutPanel();
            Title = new Label();
            tableLayoutPanel5 = new TableLayoutPanel();
            label5 = new Label();
            MinecraftVersionButton = new Button();
            label1 = new Label();
            IdLabel = new Label();
            tableLayoutPanel6 = new TableLayoutPanel();
            BanButton = new Button();
            ShadowBanButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(TagsLabel, 0, 4);
            tableLayoutPanel1.Controls.Add(label8, 0, 3);
            tableLayoutPanel1.Controls.Add(DescriptionLabel, 0, 2);
            tableLayoutPanel1.Controls.Add(label7, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel6, 0, 5);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 23.5294113F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.882353F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 29.4117641F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.882353F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 29.4117641F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.882353F));
            tableLayoutPanel1.Size = new Size(871, 623);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // TagsLabel
            // 
            TagsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TagsLabel.BackColor = SystemColors.Control;
            TagsLabel.BorderStyle = BorderStyle.None;
            TagsLabel.Enabled = false;
            TagsLabel.Location = new Point(1, 402);
            TagsLabel.Margin = new Padding(0);
            TagsLabel.Multiline = true;
            TagsLabel.Name = "TagsLabel";
            TagsLabel.ScrollBars = ScrollBars.Both;
            TagsLabel.Size = new Size(869, 181);
            TagsLabel.TabIndex = 9;
            TagsLabel.Text = "...";
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Location = new Point(4, 365);
            label8.Name = "label8";
            label8.Size = new Size(863, 36);
            label8.TabIndex = 4;
            label8.Text = "Tags";
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // EditButton
            // 
            EditButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            EditButton.Location = new Point(173, 0);
            EditButton.Margin = new Padding(0);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(521, 38);
            EditButton.TabIndex = 7;
            EditButton.Text = "EDIT";
            EditButton.UseVisualStyleBackColor = true;
            EditButton.Click += EditButton_Click;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DescriptionLabel.BackColor = SystemColors.Control;
            DescriptionLabel.BorderStyle = BorderStyle.None;
            DescriptionLabel.Enabled = false;
            DescriptionLabel.Location = new Point(1, 183);
            DescriptionLabel.Margin = new Padding(0);
            DescriptionLabel.Multiline = true;
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.ScrollBars = ScrollBars.Both;
            DescriptionLabel.Size = new Size(869, 181);
            DescriptionLabel.TabIndex = 8;
            DescriptionLabel.Text = "...";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Location = new Point(4, 146);
            label7.Name = "label7";
            label7.Size = new Size(863, 36);
            label7.TabIndex = 3;
            label7.Text = "Description";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46.164978F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53.835022F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 1, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 0);
            tableLayoutPanel2.Location = new Point(1, 1);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(869, 144);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(label2, 0, 0);
            tableLayoutPanel3.Controls.Add(label4, 0, 1);
            tableLayoutPanel3.Controls.Add(label3, 0, 2);
            tableLayoutPanel3.Controls.Add(label6, 0, 3);
            tableLayoutPanel3.Controls.Add(AuthorLabel, 1, 0);
            tableLayoutPanel3.Controls.Add(TypeLabel, 1, 1);
            tableLayoutPanel3.Controls.Add(VersionLabel, 1, 2);
            tableLayoutPanel3.Controls.Add(RankLabel, 1, 3);
            tableLayoutPanel3.Location = new Point(401, 0);
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.Size = new Size(468, 144);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(4, 1);
            label2.Name = "label2";
            label2.Size = new Size(226, 34);
            label2.TabIndex = 1;
            label2.Text = "Author";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(4, 36);
            label4.Name = "label4";
            label4.Size = new Size(226, 34);
            label4.TabIndex = 3;
            label4.Text = "Type";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(4, 71);
            label3.Name = "label3";
            label3.Size = new Size(226, 34);
            label3.TabIndex = 2;
            label3.Text = "Version";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(4, 106);
            label6.Name = "label6";
            label6.Size = new Size(226, 37);
            label6.TabIndex = 5;
            label6.Text = "Rank";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // AuthorLabel
            // 
            AuthorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AuthorLabel.AutoSize = true;
            AuthorLabel.Location = new Point(237, 1);
            AuthorLabel.Name = "AuthorLabel";
            AuthorLabel.Size = new Size(227, 34);
            AuthorLabel.TabIndex = 7;
            AuthorLabel.Text = "...";
            AuthorLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TypeLabel
            // 
            TypeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TypeLabel.AutoSize = true;
            TypeLabel.Location = new Point(237, 36);
            TypeLabel.Name = "TypeLabel";
            TypeLabel.Size = new Size(227, 34);
            TypeLabel.TabIndex = 8;
            TypeLabel.Text = "...";
            TypeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // VersionLabel
            // 
            VersionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            VersionLabel.AutoSize = true;
            VersionLabel.Location = new Point(237, 71);
            VersionLabel.Name = "VersionLabel";
            VersionLabel.Size = new Size(227, 34);
            VersionLabel.TabIndex = 9;
            VersionLabel.Text = "...";
            VersionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // RankLabel
            // 
            RankLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            RankLabel.AutoSize = true;
            RankLabel.Location = new Point(237, 106);
            RankLabel.Name = "RankLabel";
            RankLabel.Size = new Size(227, 37);
            RankLabel.TabIndex = 10;
            RankLabel.Text = "...";
            RankLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(Title, 0, 0);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel5, 0, 1);
            tableLayoutPanel4.Location = new Point(0, 0);
            tableLayoutPanel4.Margin = new Padding(0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(401, 144);
            tableLayoutPanel4.TabIndex = 2;
            // 
            // Title
            // 
            Title.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Title.AutoSize = true;
            Title.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Title.Location = new Point(3, 0);
            Title.Name = "Title";
            Title.Size = new Size(395, 72);
            Title.TabIndex = 0;
            Title.Text = "Mod";
            Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel5.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36.9186058F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63.0813942F));
            tableLayoutPanel5.Controls.Add(label5, 0, 1);
            tableLayoutPanel5.Controls.Add(MinecraftVersionButton, 1, 1);
            tableLayoutPanel5.Controls.Add(label1, 0, 0);
            tableLayoutPanel5.Controls.Add(IdLabel, 1, 0);
            tableLayoutPanel5.Location = new Point(0, 72);
            tableLayoutPanel5.Margin = new Padding(0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(401, 72);
            tableLayoutPanel5.TabIndex = 1;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(4, 36);
            label5.Name = "label5";
            label5.Size = new Size(140, 35);
            label5.TabIndex = 4;
            label5.Text = "Minecraft version";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MinecraftVersionButton
            // 
            MinecraftVersionButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MinecraftVersionButton.Location = new Point(148, 36);
            MinecraftVersionButton.Margin = new Padding(0);
            MinecraftVersionButton.Name = "MinecraftVersionButton";
            MinecraftVersionButton.Size = new Size(252, 35);
            MinecraftVersionButton.TabIndex = 11;
            MinecraftVersionButton.Text = "v1.0.0";
            MinecraftVersionButton.UseVisualStyleBackColor = true;
            MinecraftVersionButton.Click += MinecraftVersionButton_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(4, 1);
            label1.Name = "label1";
            label1.Size = new Size(140, 34);
            label1.TabIndex = 0;
            label1.Text = "Id";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // IdLabel
            // 
            IdLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(151, 1);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(246, 34);
            IdLabel.TabIndex = 6;
            IdLabel.Text = "...";
            IdLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel6.ColumnCount = 3;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel6.Controls.Add(ShadowBanButton, 2, 0);
            tableLayoutPanel6.Controls.Add(BanButton, 0, 0);
            tableLayoutPanel6.Controls.Add(EditButton, 1, 0);
            tableLayoutPanel6.Location = new Point(1, 584);
            tableLayoutPanel6.Margin = new Padding(0);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.Size = new Size(869, 38);
            tableLayoutPanel6.TabIndex = 10;
            // 
            // BanButton
            // 
            BanButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            BanButton.Location = new Point(0, 0);
            BanButton.Margin = new Padding(0);
            BanButton.Name = "BanButton";
            BanButton.Size = new Size(173, 38);
            BanButton.TabIndex = 8;
            BanButton.Text = "BAN";
            BanButton.UseVisualStyleBackColor = true;
            BanButton.Click += BanButton_Click;
            // 
            // ShadowBanButton
            // 
            ShadowBanButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ShadowBanButton.Location = new Point(694, 0);
            ShadowBanButton.Margin = new Padding(0);
            ShadowBanButton.Name = "ShadowBanButton";
            ShadowBanButton.Size = new Size(175, 38);
            ShadowBanButton.TabIndex = 9;
            ShadowBanButton.Text = "SHADOW BAN";
            ShadowBanButton.UseVisualStyleBackColor = true;
            ShadowBanButton.Click += ShadowBanButton_Click;
            // 
            // ModInfoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(895, 647);
            Controls.Add(tableLayoutPanel1);
            Name = "ModInfoForm";
            Text = "ModInfoForm";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Label Title;
        private TableLayoutPanel tableLayoutPanel3;
        private Label label1;
        private Label label2;
        private Label label5;
        private Label label6;
        private Label label3;
        private Label label4;
        private Label label7;
        private Label RankLabel;
        private Label VersionLabel;
        private Label TypeLabel;
        private Label AuthorLabel;
        private Label IdLabel;
        private Button MinecraftVersionButton;
        private Label label8;
        private Button EditButton;
        private TextBox TagsLabel;
        private TextBox DescriptionLabel;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private Button ShadowBanButton;
        private Button BanButton;
    }
}