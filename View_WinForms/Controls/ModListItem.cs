using BussinesLogic;
using Model;
using Shared;
using System;
using System.Windows.Forms;
using View_WinForms.Forms;

namespace View_WinForms.Controls
{
    public partial class ModListItem : UserControl
    {
        private string ModID;
        private MainForm Mainform;

        public ModListItem(MainForm mainform, string mod)
        {
            InitializeComponent();
            ModID = mod;
            Mainform = mainform;
            Mainform.ModDatabase.GetStringMod(mod, out string result);
            Title.Text = result;
            Mainform.ModDatabase.GetAllTags(mod, out string[] tags);
            Tags.Text = string.Join(", ", tags);
            SetStyle();
        }
        public ModListItem(MainForm mainform, MinecraftModDTO mod)
        {
            InitializeComponent();
            ModID = mod.Id;
            Mainform = mainform;
            Title.Text = mod.ToString();
            Tags.Text = string.Join(", ", mod.Tags);
            SetStyle();
        }

        private void SetStyle()
        {
            Mainform.ModDatabase.MinecraftVersionManager.IsCorrectForMinecraftVersion(ModID, Mainform.MinecraftVersion, out bool versionIsCorrect);
            if (versionIsCorrect)
            {
                BackColor = SystemColors.ControlLightLight;
                Tags.BackColor = SystemColors.Control;
            }
            else
            {
                BackColor = SystemColors.ControlLight;
                Tags.BackColor = SystemColors.ScrollBar;
            }
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            Mainform.RaiseReadMod(ModID);
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            Mainform.RaiseDeleteMod(ModID);
        }
    }
}
