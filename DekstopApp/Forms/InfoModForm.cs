using Model;
using BussinesLogic;

namespace View_WinForms
{
    public partial class InfoModForm : Form
    {
        MainForm Mainform;
        string ModID;

        private void FormUpdate()
        {
            Mainform.ModDatabase.Read(ModID, out var mod);
            TitleText.Text = $"[{mod.Id}] {mod.Name}";
            AuthorText.Text = mod.Author;
            RankText.Text = mod.Rank.ToString();
            TypeText.Text = mod.IsJavaMod ? "Java Mod" : "Bedrock Mod";
            VersionText.Text = mod.Version.ToString();
            MinecraftVersionText.Text = mod.MinecraftVersion.ToString();
            DescriptionText.Text = mod.Description.Replace("\n", Environment.NewLine);
            TagsText.Text = string.Join(Environment.NewLine, mod.Tags);

            Mainform.ModDatabase.CheckStatusMod(ModID, out ModStatus status);
            if (status == ModStatus.Banned)
            {
                ChangeButton.Enabled = false;
                MinecraftVersionEdit.Enabled = false;
            }
            else
            {
                ChangeButton.Enabled = true;
                MinecraftVersionEdit.Enabled = true;
            }
        }

        public InfoModForm(MainForm mainform, string mod)
        {
            InitializeComponent();
            Mainform = mainform;
            ModID = mod;
            FormUpdate();
        }

        private void ChangeButton_Click(object sender, EventArgs e)
        {
            new EditModForm(Mainform, ModID).ShowDialog();
            FormUpdate();
        }

        private void MinecraftVersionEdit_Click(object sender, EventArgs e)
        {
            Mainform.ModDatabase.Read(ModID, out var mod);
            var mmve = new ModMinecraftVersionEdit(Mainform, ModID, mod.MinecraftVersion);
            mmve.ShowDialog();
            ModID = mmve.ModID;
            FormUpdate();
        }
    }
}
