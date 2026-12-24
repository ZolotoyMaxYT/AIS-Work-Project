using BussinesLogic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using System.ComponentModel;
using Model;

namespace Shared_WPF.ViewModels;

public class MainViewModel : BaseViewModel
{
    public ICommand LoadCommand { get; private set; }
    public ICommand CreateNewModCommand { get; private set; }
    public ICommand DeleteModCommand { get; private set; }
    public ICommand ReadModCommand { get; private set; }
    public ICommand ChangeMinecraftVersionCommand { get; private set; }

    public ObservableCollection<ModListItem> ModList { get; } = new();

    /// <summary>
    /// Text for TextBlock
    /// </summary>
    public string MinecraftVersionText
    {
        get => $"{Model.MinecraftVersion} (EDIT)";
    }

    public MainViewModel(ModWPFModel model) : base(model)
    {
        LoadCommand = new RelayCommand(Load);
        CreateNewModCommand = new RelayCommand(CreateNewMod);
        DeleteModCommand = new RelayCommand(DeleteMod);
        ReadModCommand = new RelayCommand(ReadMod);
        ChangeMinecraftVersionCommand = new RelayCommand(ChangeMinecraftVersion);

        // End
        Load(null);
    }

    private void Load(object? parameter)
    {
        ModList.Clear();
        var mods = Model.Database.ModListManager.GetListOfMods(Model.Database.ModListManager.GetListOfIDMods());
        foreach (var mod in mods) ModList.Add(new(mod.Id, mod.ToString(), string.Join(", ", mod.Tags), mod.MinecraftVersion.IsCorrectFor(Model.MinecraftVersion)) { ReadModCommand = this.ReadModCommand, DeleteModCommand = this.DeleteModCommand });
    }
    private void CreateNewMod(object parameter)
    {
        var vm = Model.ViewModelManager.ViewModelCreateNewMod();
        var v = Model.ViewManager.ViewCreateNew(vm);
        v.ShowDialog();
        ModList.Add(new ModListItem(vm.Mod.Id, vm.Mod.ToString(), string.Join(", ", vm.Mod.Tags), vm.Mod.MinecraftVersion.IsCorrectFor(Model.MinecraftVersion)) { ReadModCommand = this.ReadModCommand, DeleteModCommand = this.DeleteModCommand });
    }
    private void DeleteMod(object id)
    {
        switch (Model.Database.Delete((string)id))
        {
            case IsNotExistResult.NotID:
                SendWarning($"[{id}] is not ID");
                break;
            case IsNotExistResult.IsNotExist:
                SendWarning($"Mod [{id}] is not exist");
                break;
            case IsNotExistResult.Successful:
                SendMessage($"Mod [{id}] is deleted!");
                FindMod((string)id, out var item);
                ModList.Remove(item!);
                break;
        }
    }
    private void ReadMod(object id)
    {
        var vm = Model.ViewModelManager.ViewModelReadMod((string)id, out var result);

        switch (result)
        {
            case IsNotExistResult.NotID:
                SendWarning($"[{id}] is not ID");
                break;
            case IsNotExistResult.IsNotExist:
                SendWarning($"Mod [{id}] is not exist");
                break;
            case IsNotExistResult.Successful:
                FindMod((string)id, out var item);
                var v = Model.ViewManager.ViewRead(vm!);
                v.ShowDialog();
                item!.Id     = vm!.Mod.Id;
                item!.Title  = vm!.Mod.ToString();
                item!.Tags   = string.Join(", ", vm!.Mod.Tags);
                item!.IsCorrectVersion = vm!.Mod.MinecraftVersion.IsCorrectFor(Model.MinecraftVersion);
                break;
        }
    }
    private void ChangeMinecraftVersion(object parameter)
    {
        Model.ViewManager.ViewChangeMinecraftVersionForUser(Model.ViewModelManager.ChangeMinecraftVersionForUser()!).ShowDialog();
        OnPropertyChanged(nameof(MinecraftVersionText));
        Load(null);
    }


    private void FindMod(string id, out ModListItem? item)
    {
        foreach (var mod in ModList)
        {
            if (mod.Id == id)
            {
                item = mod;
                return;
            }
        }
        item = null;
    }
}
