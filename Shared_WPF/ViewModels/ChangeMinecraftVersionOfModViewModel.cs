using BussinesLogic;
using Model;
using System.Windows;
using System.Windows.Input;

namespace Shared_WPF.ViewModels;

public class ChangeMinecraftVersionOfModViewModel : BaseViewModel
{
    public ICommand DoneCommand { get; private set; }

    public EditableMinecraftModDTO Mod { get; private set; }

    private ModMinecraftVersion minecraftVersion;
    public ModMinecraftVersion MinecraftVersion 
    {
        get => minecraftVersion;
        set
        {
            minecraftVersion = value;
            OnPropertyChanged(nameof(MinecraftVersion));
        }
    }

    public ChangeMinecraftVersionOfModViewModel(ModWPFModel model, EditableMinecraftModDTO mod) : base(model) 
    {
        Mod = mod;
        DoneCommand = new RelayCommand(Done);
        MinecraftVersion = Mod.MinecraftVersion;
    }
    private void Done(object parameter)
    {
        switch (Model.Database.ChangeMinecraftVersionForMod(Mod.Id, MinecraftVersion, out string newId))
        {
            case IsNotCorrectVersionResult.NotID:
                SendWarning($"[{Mod.Id}] is not ID");
                break;
            case IsNotCorrectVersionResult.IsNotExist:
                SendWarning($"Mod [{Mod.Id}] is not exist");
                break;
            case IsNotCorrectVersionResult.NoCorrectVersion:
                SendWarning($"Version ({Mod.MinecraftVersion}) is incorrect");
                break;
            case IsNotCorrectVersionResult.Successful:
                if (newId == Mod.Id)
                {
                    SendMessage($"Minecraft Version of mod [{Mod.Id}] is updated!");
                    Model.Database.Read(Mod.Id, out var data);
                    Mod.Update(data);
                }
                else
                {
                    SendMessage($"Minecraft Version of mod [{Mod.Id}] is updated!{Environment.NewLine}P.S. new ID is [{newId}]");
                    Model.Database.Read(newId, out var data);
                    Mod.Update(data);
                }
                Close?.Invoke();
                break;
        }
    }
}
