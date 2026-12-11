using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;
using View_WinForms.Controls;

namespace View_WinForms.Forms
{
    public partial class ModEditForm : Form
    {
        private MainForm MainForm;
        private MinecraftModDTO Mod;
        public ModEditForm(MainForm mainForm, MinecraftModDTO data)
        {
            InitializeComponent();
            MainForm = mainForm;
            Mod = data;

            NameInput.Text = Mod.Name;
            AuthorInput.Text = Mod.Author;
            versionInput1.Version = Mod.Version;
            versionInput1.UpdateInputs();
            RankInput.Value = Mod.Rank;
            DescriptionInput.Text = Mod.Description.Replace("\n", Environment.NewLine);
            TagsInput.Text = string.Join(Environment.NewLine, Mod.Tags);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Mod.Name = NameInput.Text;
            Mod.Author = AuthorInput.Text;
            Mod.Version = versionInput1.Version;
            Mod.Rank = (int)RankInput.Value;
            Mod.Description = DescriptionInput.Text.Replace(Environment.NewLine, "\n");
            Mod.Tags = TagsInput.Text.Split(Environment.NewLine);
            MainForm.RaiseUpdateMod(new(Mod.Id, Mod.Name, Mod.Description, Mod.Author, Mod.Version, Mod.Rank, Mod.Tags));
            
            if (MainForm.IsOperationSucceeded) Close();
        }
    }
}
