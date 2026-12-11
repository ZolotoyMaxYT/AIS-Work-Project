using BussinesLogic;
using Model;
using Ninject;
using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using View_WinForms.Controls;
using View_WinForms.Forms;

namespace View_WinForms;

public partial class MainForm : Form, IView
{
    public IKernel NinjectKernel;
    public IModDatabase ModDatabase;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public EntityVersion MinecraftVersion { get; set; } = new(TypeVersion.Release, 1, 7, 10);
    public bool IsOperationSucceeded { get; private set; } = false;
    private Label HiddenLabel = new Label() { Width = 494, Margin = new(0) };


    #region View

    public event EventHandler<MinecraftModDTO> RequestCreateNewMod;
    public event EventHandler<string> RequestDeleteMod;
    public event EventHandler<UpdateModEventArgs> RequestUpdateMod;
    public event EventHandler<string> RequestReadMod;
    public event EventHandler<ChangeMinecraftVersionForModEventArgs> RequestChangeMinecraftVersionOfMod;
    public event EventHandler<EntityVersion> RequestChangeMinecraftVersionOfUser;
    public event EventHandler<string> RequestBanMod;
    public event EventHandler<string> RequestShadowBanMod;
    public event Action RequestGetModList;
    public event Action RequestGetFullModList;
    public event EventHandler<string> RequestModListByTag;

    public void ShowMod(MinecraftModDTO mod)
    {
        new ModInfoForm(this, mod).ShowDialog();
    }
    public void ShowModList(MinecraftModDTO[] mods)
    {
        ModList.Controls.Clear();
        ModList.Controls.Add(HiddenLabel);
        foreach (var item in mods)
        {
            var a = new ModListItem(this, item)
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            ModList.Controls.Add(a);
        }
    }
    public void ShowMessage(string message)
    {
        MessageBox.Show(message, "Message");
    }
    public void ShowWarning(string message)
    {
        MessageBox.Show(null, message, "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    public void ShowMinecraftVersion(EntityVersion version)
    {
        MinecraftVersion = version;
        MinecraftVersionButton.Text = $"Minecraft version: {version}";
    }
    public void ShowTagList(string[] tags)
    {
        throw new NotImplementedException();
    }

    public void Run()
    {
        ShowDialog();
    }

    public void UpdateResult(bool result)
    {
        IsOperationSucceeded = result;
    }

    #endregion

    #region Raise

    /// <summary>
    /// Raise message: Get mod list
    /// </summary>
    public void RaiseGetModList()
    {
        IsOperationSucceeded = false;
        RequestGetModList?.Invoke();
    }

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
    public void RaiseUpdateMod(UpdateModEventArgs args)
    {
        IsOperationSucceeded = false;
        RequestUpdateMod?.Invoke(this, args);
    }
    /// <summary>
    /// Raise message: Read mod
    /// </summary>
    public void RaiseReadMod(string id)
    {
        IsOperationSucceeded = false;
        RequestReadMod?.Invoke(this, id);
    }
    /// <summary>
    /// Raise message: Change minecraft version of mod
    /// </summary>
    public void RaiseChangeMinecraftVersionOfMod(ChangeMinecraftVersionForModEventArgs args)
    {
        IsOperationSucceeded = false;
        RequestChangeMinecraftVersionOfMod?.Invoke(this, args);
    }
    /// <summary>
    /// Raise message: Change minecraft version of user
    /// </summary>
    public void RaiseChangeMinecraftVersionOfUser(EntityVersion version)
    {
        IsOperationSucceeded = false;
        RequestChangeMinecraftVersionOfUser?.Invoke(this, version);
        ShowMinecraftVersion(version);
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
        RequestGetModList?.Invoke();
        ModList.SizeChanged += ModList_SizeChanged;
    }

    private void ModList_SizeChanged(object sender, EventArgs e)
    {
        HiddenLabel.Width = ModList.VerticalScroll.Visible ? ModList.Width - 30 : ModList.Width;
    }

    private void CreateButton_Click(object? sender, EventArgs e)
    {
        new ModCreateForm(this).ShowDialog();
    }

    private void MinecraftVersionButton_Click(object sender, EventArgs e)
    {
        new MinecraftVersionEditForm(this).ShowDialog();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        ShowMinecraftVersion(new(TypeVersion.Release, 1, 7, 10));
        RequestGetModList?.Invoke();
    }
}
