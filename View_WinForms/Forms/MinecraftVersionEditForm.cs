using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace View_WinForms.Forms
{
    public partial class MinecraftVersionEditForm : Form
    {
        MainForm MainForm;

        public MinecraftVersionEditForm(MainForm mainForm)
        {
            InitializeComponent();
            MainForm = mainForm;
            versionInput1.Version = mainForm.MinecraftVersion;
            versionInput1.UpdateInputs();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            versionInput1.UpdateChanges();
            MainForm.RaiseChangeMinecraftVersionOfUser(versionInput1.Version);

            if (MainForm.IsOperationSucceeded)
            {
                MainForm.RaiseGetModList();
                Close();
            }
        }
    }
}
