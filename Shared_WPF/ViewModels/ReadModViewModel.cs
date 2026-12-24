using BussinesLogic;
using Model;
using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Windows.Input;

namespace Shared_WPF.ViewModels;

public class ReadModViewModel : BaseViewModel
{
    public ICommand EditCommand { get; private set; }
    public ICommand ChangeMinecraftVersionCommand { get; private set; }
    public ICommand BanCommand { get; private set; }
    public ICommand ShadowBanCommand { get; private set; }

    public EditableMinecraftModDTO Mod { get; set; }

    /// <summary>
    /// Text for TextBlock
    /// </summary>
    public string TextTags
    {
        get => string.Join(Environment.NewLine, Mod.Tags);
    }
    /// <summary>
    /// Text for TextBlock
    /// </summary>
    public string Description
    {
        get => Mod.Description.Replace("\n", Environment.NewLine);
        set => Mod.Description = value.Replace(Environment.NewLine, "\n");
    }
    /// <summary>
    /// Text for TextBlock
    /// </summary>
    public string ModType
    {
        get => Mod.IsJavaMod ? "Java mod" : "Bedrock mod";
    }
    /// <summary>
    /// Text for TextBlock
    /// </summary>
    public string MinecraftVersion
    {
        get => $"{Mod.MinecraftVersion}";
    }
    /// <summary>
    /// Text for TextBlock
    /// </summary>
    public string Status
    {
        get => Mod.Status switch
        {
            ModStatus.Active => "ACTIVE",
            ModStatus.Banned => "BAN",
            ModStatus.ShadowBanned => "SHADOW BAN",
            _ => "[ERROR]"
        };
    }

    public ReadModViewModel(ModWPFModel model, EditableMinecraftModDTO mod) : base(model)
    {
        Mod = mod;
        EditCommand = new RelayCommand(Edit);
        ChangeMinecraftVersionCommand = new RelayCommand(ChangeMinecraftVersion);
        BanCommand = new RelayCommand(Ban);
        ShadowBanCommand = new RelayCommand(ShadowBan);
    }
    private void Edit(object parameter)
    {
        if (Mod is null || Mod.Status != ModStatus.Active) return;
        Model.ViewManager.ViewEdit(new(Model, Mod)).ShowDialog();
        OnPropertyChanged(nameof(TextTags));
        OnPropertyChanged(nameof(Description));
    }
    private void ChangeMinecraftVersion(object parameter)
    {
        if (Mod is null || Mod.Status != ModStatus.Active) return;
        Model.ViewManager.ViewChangeMinecraftVersionOfMod(Model.ViewModelManager.ChangeMinecraftVersionOfMod(Mod)!).ShowDialog();
        OnPropertyChanged(nameof(MinecraftVersion));
    }
    private void Ban(object parameter)
    {
        if (Mod is null) return;
        switch (Model.Database.BanMod(Mod.Id))
        {
            case IsBanResult.NotID:
                SendWarning($"[{Mod.Id}] is not ID");
                break;
            case IsBanResult.IsNotExist:
                SendWarning($"Mod [{Mod.Id}] is not exist");
                break;
            case IsBanResult.IsBan:
                SendWarning($"Mod [{Mod.Id}] is already banned");
                break;
            case IsBanResult.Successful:
                SendMessage($"Mod [{Mod.Id}] is banned!");
                Model.Database.Read(Mod.Id, out var data);
                Mod.Update(data);
                OnPropertyChanged(nameof(TextTags));
                OnPropertyChanged(nameof(Description));
                OnPropertyChanged(nameof(Status));
                break;
        }
    }
    private void ShadowBan(object parameter)
    {
        if (Mod is null) return;
        switch (Model.Database.ShadowBan(Mod.Id))
        {
            case IsBanResult.NotID:
                SendWarning($"[{Mod.Id}] is not ID");
                return;
            case IsBanResult.IsNotExist:
                SendWarning($"Mod [{Mod.Id}] is not exist");
                return;
            case IsBanResult.IsBan:
                SendWarning($"Mod [{Mod.Id}] is already shadow banned");
                return;
            case IsBanResult.Successful:
                SendMessage($"Mod [{Mod.Id}] is shadow banned!");
                Model.Database.Read(Mod.Id, out var data);
                Mod.Update(data);
                OnPropertyChanged(nameof(Status));
                break;
        }
    }
}
