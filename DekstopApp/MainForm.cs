using BussinesLogic;
using Model;
using Ninject;
using Shared;

namespace View_WinForms
{
    public partial class MainForm : Form, IView
    {
        public IKernel NinjectKernel;
        public IModDatabase ModDatabase;
        public EntityVersion MinecraftVersion = new(TypeVersion.Release, 1, 7, 10);
        public bool IsOperationSucceeded { get; private set; } = false;

        private Label hiddenLabel = new()
        {
            AutoSize = false,
            Text = "",
            Height = 1
        };

        #region View

        public event EventHandler<MinecraftModDTO> RequestCreateNewMod;
        public event EventHandler<string> RequestDeleteMod;
        public event EventHandler<UpdateModEventArgs> RequestUpdateMod;
        public event EventHandler<string> RequestReadMod;
        public event EventHandler<string> RequestChangeMinecraftVersionOfMod;
        public event EventHandler<EntityVersion> RequestChangeMinecraftVersionOfUser;
        public event EventHandler<string> RequestBanMod;
        public event EventHandler<string> RequestShadowBanMod;

        public void ShowModList(MinecraftModDTO[] mods)
        {
            ModList.Controls.Clear();
            ModList.Controls.Add(hiddenLabel);
            foreach (var item in mods)
            {
                var a = new ModListItem(this, item)
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Width = ModList.Width - 50,
                };
                ModList.Controls.Add(a);
            }
            ModList_SizeChange(null, new());
        }
        public void ShowModList(string[] mods)
        {
            ModList.Controls.Clear();
            ModList.Controls.Add(hiddenLabel);
            foreach (var item in mods)
            {
                var a = new ModListItem(this, item)
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Width = ModList.Width - 50,
                };
                ModList.Controls.Add(a);
            }
            ModList_SizeChange(null, new());
        }
        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Message");
        }
        public void ShowWarning(string message)
        {
            MessageBox.Show(null, message, "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public void Run()
        {
            throw new NotImplementedException();
        }

        public void UpdateResult(bool result)
        {
            IsOperationSucceeded = result;
        }

        #endregion

        #region Raise

        /// <summary>
        /// Raise message: Create new mod
        /// </summary>
        public void RaiseCreateNewMod(MinecraftModDTO mod)
        {
            IsOperationSucceeded = false;
            RequestCreateNewMod?.Invoke(this, mod);
        }
        /// <summary>
        /// Raise message: Delete mod
        /// </summary>
        public void RaiseDeleteMod(string modid)
        {
            IsOperationSucceeded = false;
            RequestDeleteMod?.Invoke(this, modid);
        }
        /// <summary>
        /// Raise message: Update mod
        /// </summary>
        public void RaiseUpdateMod(UpdateModEventArgs mod)
        {
            IsOperationSucceeded = false;
            RequestUpdateMod?.Invoke(this, mod);
        }
        /// <summary>
        /// Raise message: Read mod
        /// </summary>
        public void RaiseReadMod(string modid)
        {
            IsOperationSucceeded = false;
            RequestReadMod?.Invoke(this, modid);
        }
        /// <summary>
        /// Raise message: Change minecraft version of mod
        /// </summary>
        public void RaiseChangeMinecraftVersionOfMod(string modid)
        {
            IsOperationSucceeded = false;
            RequestChangeMinecraftVersionOfMod?.Invoke(this, modid);
        }
        /// <summary>
        /// Raise message: Change minecraft version of user
        /// </summary>
        public void RaiseChangeMinecraftVersionOfUser(EntityVersion version)
        {
            IsOperationSucceeded = false;
            RequestChangeMinecraftVersionOfUser?.Invoke(this, version);
            MinecraftVersion = version;
            ModVersionUpdate();
        }
        /// <summary>
        /// Raise message: Ban mod
        /// </summary>
        public void RaiseBanMod(string modid)
        {
            IsOperationSucceeded = false;
            RequestBanMod?.Invoke(this, modid);
        }
        /// <summary>
        /// Raise message: Shadow ban mod
        /// </summary>
        public void RaiseShadowBanMod(string modid)
        {
            IsOperationSucceeded = false;
            RequestShadowBanMod?.Invoke(this, modid);
        }

        #endregion

        public MainForm()
        {
            InitializeComponent();
            NinjectKernel = new StandardKernel(new SimpleConfigModule());
            ModDatabase = NinjectKernel.Get<ModDatabase>();
            SizeChanged += ModList_SizeChange;
            ModVersionUpdate();
        }

        public void ModVersionUpdate()
        {
            MinecraftVersionButton.Text = $"Minecraft version is {MinecraftVersion} (click to change)";
        }

        private void ModList_SizeChange(object? sender, EventArgs e)
        {
            if (ModList.VerticalScroll.Visible)
            {
                hiddenLabel.Width = ModList.Width - 25;
            }
            else
            {
                hiddenLabel.Width = ModList.Width - 10;
            }
        }


        private void CreateButton_Click(object? sender, EventArgs e)
        {
            new NewModForm(this).ShowDialog();
        }

        private void MinecraftVersionButton_Click(object sender, EventArgs e)
        {
            new MinecraftVersionEdit(this).ShowDialog();
        }

        private void BanButton_Click(object sender, EventArgs e)
        {
            new BanForm(this, ModStatus.Banned).ShowDialog();
        }

        private void ShadowBanButton_Click(object sender, EventArgs e)
        {
            new BanForm(this, ModStatus.ShadowBanned).ShowDialog();
        }
    }
}
