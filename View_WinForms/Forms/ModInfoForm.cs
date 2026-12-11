using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace View_WinForms.Forms
{
    public partial class ModInfoForm : Form
    {
        private MainForm MainForm;
        private MinecraftModDTO Mod;

        public ModInfoForm(MainForm mainForm, MinecraftModDTO data)
        {
            InitializeComponent();
            MainForm = mainForm;
            Mod = data;
            ReadMod();
        }

        public void ReadMod()
        {
            Title.Text = Mod.Name;
            IdLabel.Text = Mod.Id;
            AuthorLabel.Text = Mod.Author;
            VersionLabel.Text = Mod.Version.ToString();
            TypeLabel.Text = Mod.IsJavaMod ? "Java" : "Bedrock";
            RankLabel.Text = Mod.Rank.ToString();
            MinecraftVersionButton.Text = Mod.MinecraftVersion.ToString();
            DescriptionLabel.Text = Mod.Description.Replace("\n", Environment.NewLine);
            TagsLabel.Text = string.Join(Environment.NewLine, Mod.Tags);

            switch (Mod.Status)
            {
                case Model.ModStatus.Active:
                    BanButton.Enabled = true;
                    ShadowBanButton.Enabled = true;
                    break;
                case Model.ModStatus.Banned:
                    BanButton.Enabled = false;
                    ShadowBanButton.Enabled = true;
                    break;
                case Model.ModStatus.ShadowBanned:
                    BanButton.Enabled = true;
                    ShadowBanButton.Enabled = false;
                    break;
            }
        }

        private void MinecraftVersionButton_Click(object sender, EventArgs e)
        {
            new ModMinecraftVersionEditForm(MainForm, Mod).ShowDialog();

            if (MainForm.IsOperationSucceeded)
            {
                MinecraftVersionButton.Text = Mod.MinecraftVersion.ToString();
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            new ModEditForm(MainForm, Mod).ShowDialog();

            if (MainForm.IsOperationSucceeded)
            {
                ReadMod();
                MainForm.RaiseGetModList();
            }
        }

        private void BanButton_Click(object sender, EventArgs e)
        {
            MainForm.RaiseBanMod(Mod.Id);

            if (MainForm.IsOperationSucceeded)
            {
                ReadMod();
                MainForm.RaiseGetModList();
            }
        }

        private void ShadowBanButton_Click(object sender, EventArgs e)
        {
            MainForm.RaiseShadowBanMod(Mod.Id);

            if (MainForm.IsOperationSucceeded)
            {
                ReadMod();
                MainForm.RaiseGetModList();
            }
        }
    }
}
