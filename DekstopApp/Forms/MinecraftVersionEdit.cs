using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace View_WinForms
{
    public partial class MinecraftVersionEdit : Form
    {
        MainForm MainForm;

        public MinecraftVersionEdit(MainForm mainform)
        {
            InitializeComponent();
            MainForm = mainform;
            versionInput1.Version = MainForm.MinecraftVersion;
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            MainForm.RaiseChangeMinecraftVersionOfUser(versionInput1.Version);
        }
    }
}
