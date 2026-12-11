using Shared;
using View_WinForms.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace View_WinForms.Forms
{
    public partial class ModMinecraftVersionEditForm : Form
    {
        private MainForm MainForm;
        private MinecraftModDTO Mod;

        public ModMinecraftVersionEditForm(MainForm mainForm, MinecraftModDTO data)
        {
            InitializeComponent();
            MainForm = mainForm;
            Mod = data;
            versionInput1.Version = Mod.MinecraftVersion.First;
            versionInput1.UpdateInputs();
            versionInput2.Version = Mod.MinecraftVersion.Last;
            versionInput2.UpdateInputs();
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            versionInput1.UpdateChanges();
            versionInput2.UpdateChanges();
            Mod.MinecraftVersion = new(versionInput1.Version, versionInput2.Version);
            MainForm.RaiseChangeMinecraftVersionOfMod(new(Mod.Id, Mod.MinecraftVersion));

            if (MainForm.IsOperationSucceeded) Close();
        }
    }
}
