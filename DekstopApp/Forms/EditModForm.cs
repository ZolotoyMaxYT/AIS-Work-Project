using Model;
using BussinesLogic;
using System;
using System.Windows.Forms;

namespace View_WinForms
{
    public partial class EditModForm : Form
    {
        MainForm Mainform;
        string ModID;
        public EditModForm(MainForm mainform, string mod)
        {
            InitializeComponent();
            Mainform = mainform;
            ModID = mod;
            Mainform.ModDatabase.Read(ModID, out var data);
            IDText.Text = data.Id;
            NameInput.Text = data.Name;
            AuthorInput.Text = data.Author;
            DescriptionInput.Text = data.Description.Replace("\n", Environment.NewLine);
            versionInput1.Version = data.Version;
            TypeText.Text = data.IsJavaMod ? "Java mod" : "Bedrock mod";
            RankInput.Value = data.Rank;
            TagsInput.Text = string.Join(Environment.NewLine, data.Tags);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            Mainform.RaiseUpdateMod(new(
                ModID,
                NameInput.Text,
                DescriptionInput.Text.Replace(Environment.NewLine, "\n"),
                AuthorInput.Text,
                versionInput1.Version,
                (int)RankInput.Value,
                TagsInput.Text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).ToArray()
            ));
            if (Mainform.IsOperationSucceeded) Close();
        }
    }
}
