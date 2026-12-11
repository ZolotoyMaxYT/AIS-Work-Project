using System;
using System.Windows.Forms;
using Model;
using BussinesLogic;

namespace View_WinForms
{
    public partial class NewModForm : Form
    {
        MainForm Mainform;
        public NewModForm(MainForm mainform)
        {
            InitializeComponent();
            Mainform = mainform;
            IsJavaInput.SelectedIndex = 0;
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            if (IsJavaInput.SelectedIndex == -1)
            {
                Mainform.ShowWarning($"Incorrect mod type \"{IsJavaInput.Text}\"!");
                return;
            }
            
            if (MinecraftVersionFirstInput.Version > MinecraftVersionLastInput.Version)
            {
                Mainform.ShowWarning("Incorrect minecraft version! First bigger than last!");
                return;
            }

            MinecraftVersionFirstInput.UpdateChanges();
            MinecraftVersionLastInput.UpdateChanges();
            Mainform.RaiseCreateNewMod(new(
                IDInput.Text, 
                NameInput.Text, 
                DescriptionInput.Text.Replace(Environment.NewLine, "\n"), 
                AuthorInput.Text, 
                VersionInput.Version, 
                new(MinecraftVersionFirstInput.Version, MinecraftVersionLastInput.Version), 
                IsJavaInput.SelectedIndex == 0, 
                (int)RankInput.Value, 
                TagsInput.Text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries),
                ModStatus.Active
            ));
        }
    }
}
