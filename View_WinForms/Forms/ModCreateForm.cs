using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace View_WinForms.Forms
{
    public partial class ModCreateForm : Form
    {
        MainForm MainForm;
        public ModCreateForm(MainForm mainForm)
        {
            InitializeComponent();
            MainForm = mainForm;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (TypeInput.SelectedIndex == -1)
            {
                MainForm.ShowWarning("Undefined type!\n Select JAVA or BEDROCK!");
            }
            MainForm.RaiseCreateNewMod(new(IdInput.Text, NameInput.Text, DescriptionInput.Text.Replace(Environment.NewLine, "\n"), AuthorInput.Text, versionInput1.Version, new(versionInput2.Version, versionInput3.Version), TypeInput.SelectedIndex == 0, (int)RankInput.Value, TagsInput.Text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries), Model.ModStatus.Active));

            if (MainForm.IsOperationSucceeded)
            {
                MainForm.RaiseGetModList();
                Close();
            }
        }
    }
}
