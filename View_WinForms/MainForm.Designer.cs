namespace View_WinForms
{
    partial class MainForm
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
            CreateButton = new Button();
            ModList = new FlowLayoutPanel();
            MinecraftVersionButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Controls.Add(CreateButton, 1, 2);
            tableLayoutPanel1.Controls.Add(ModList, 1, 1);
            tableLayoutPanel1.Controls.Add(MinecraftVersionButton, 1, 0);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Size = new Size(625, 571);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // CreateButton
            // 
            CreateButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CreateButton.BackColor = SystemColors.ButtonHighlight;
            CreateButton.FlatStyle = FlatStyle.Flat;
            CreateButton.Location = new Point(65, 516);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(494, 52);
            CreateButton.TabIndex = 1;
            CreateButton.Text = "CREATE NEW MOD";
            CreateButton.UseVisualStyleBackColor = false;
            CreateButton.Click += CreateButton_Click;
            // 
            // ModList
            // 
            ModList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ModList.AutoScroll = true;
            ModList.FlowDirection = FlowDirection.TopDown;
            ModList.Location = new Point(65, 60);
            ModList.Name = "ModList";
            ModList.Size = new Size(494, 450);
            ModList.TabIndex = 0;
            // 
            // MinecraftVersionButton
            // 
            MinecraftVersionButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MinecraftVersionButton.BackColor = SystemColors.ButtonHighlight;
            MinecraftVersionButton.FlatStyle = FlatStyle.Flat;
            MinecraftVersionButton.Location = new Point(65, 3);
            MinecraftVersionButton.Name = "MinecraftVersionButton";
            MinecraftVersionButton.Size = new Size(494, 51);
            MinecraftVersionButton.TabIndex = 2;
            MinecraftVersionButton.Text = "MinecraftVersion";
            MinecraftVersionButton.UseVisualStyleBackColor = false;
            MinecraftVersionButton.Click += MinecraftVersionButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(649, 595);
            Controls.Add(tableLayoutPanel1);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel ModList;
        private Button CreateButton;
        private Button MinecraftVersionButton;
    }
}