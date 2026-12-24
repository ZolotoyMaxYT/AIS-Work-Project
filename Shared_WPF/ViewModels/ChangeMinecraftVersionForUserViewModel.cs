using BussinesLogic;
using Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Shared_WPF.ViewModels;

public class ChangeMinecraftVersionForUserViewModel : BaseViewModel
{
    public ICommand DoneCommand { get; private set; }
    private EntityVersion version;
    public EntityVersion Version
    {
        get => version;
        set
        {
            version = value;
            OnPropertyChanged(nameof(Version));
        }
    }

    public ChangeMinecraftVersionForUserViewModel(ModWPFModel model) : base(model)
    {
        DoneCommand = new RelayCommand(Done);
        Version = Model.MinecraftVersion;
    }
    private void Done(object parameter)
    {
        SendMessage($"Minecraft Version of user is updated!");
        Model.MinecraftVersion = Version;
        Close?.Invoke();
    }
}