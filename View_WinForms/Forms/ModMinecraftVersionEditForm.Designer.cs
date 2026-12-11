using View_WinForms.Controls;

namespace View_WinForms.Forms
{
    partial class ModMinecraftVersionEditForm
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
            OkButton = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            versionInput1 = new VersionInput();
            versionInput2 = new VersionInput();
            label1 = new Label();
            label2 = new Label();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(OkButton, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 63.1147537F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 36.8852463F));
            tableLayoutPanel1.Size = new Size(544, 122);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // OkButton
            // 
            OkButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OkButton.Location = new Point(3, 80);
            OkButton.Name = "OkButton";
            OkButton.Size = new Size(538, 39);
            OkButton.TabIndex = 0;
            OkButton.Text = "OK";
            OkButton.UseVisualStyleBackColor = true;
            OkButton.Click += OkButton_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(label2, 1, 1);
            tableLayoutPanel2.Controls.Add(versionInput1, 0, 0);
            tableLayoutPanel2.Controls.Add(versionInput2, 1, 0);
            tableLayoutPanel2.Controls.Add(label1, 0, 1);
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 62.608696F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 37.391304F));
            tableLayoutPanel2.Size = new Size(544, 77);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // versionInput1
            // 
            versionInput1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            versionInput1.Location = new Point(3, 3);
            versionInput1.Name = "versionInput1";
            versionInput1.Size = new Size(266, 42);
            versionInput1.TabIndex = 0;
            // 
            // versionInput2
            // 
            versionInput2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            versionInput2.Location = new Point(275, 3);
            versionInput2.Name = "versionInput2";
            versionInput2.Size = new Size(266, 42);
            versionInput2.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            label1.Location = new Point(3, 48);
            label1.Name = "label1";
            label1.Size = new Size(266, 29);
            label1.TabIndex = 2;
            label1.Text = "First";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            label2.Location = new Point(275, 48);
            label2.Name = "label2";
            label2.Size = new Size(266, 29);
            label2.TabIndex = 3;
            label2.Text = "Last";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ModMinecraftVersionEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 146);
            Controls.Add(tableLayoutPanel1);
            Name = "ModMinecraftVersionEditForm";
            Text = "ModMinecraftVersionEditForm";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button OkButton;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label2;
        private VersionInput versionInput1;
        private VersionInput versionInput2;
        private Label label1;
    }
}