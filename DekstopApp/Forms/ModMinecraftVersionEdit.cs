using BussinesLogic;
using BussinesLogic.Interfaces;
using Model;
using System.Data.Entity;

namespace View_WinForms
{
    public partial class ModMinecraftVersionEdit : Form
    {
        private MainForm Mainform;
        public string ModID { get; private set; }
        private ModMinecraftVersion Version;

        public ModMinecraftVersionEdit(MainForm mainform, string mod, ModMinecraftVersion version)
        {
            InitializeComponent();
            Mainform = mainform;
            ModID = mod;
            Version = version;
            versionInput1.Version = Version.First;
            versionInput2.Version = Version.Last;
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            versionInput1.UpdateChanges();
            versionInput2.UpdateChanges();
            Mainform.RaiseChangeMinecraftVersionOfMod(ModID);
        }
    }
}
