using BussinesLogic;
using Model;
using Ninject;
using Shared_WPF.ViewModels;

namespace Shared_WPF;

/// <summary>
/// Create and control ViewModels WPF
/// </summary>
public sealed class ViewModelManager : IViewModelManager
{
    public ModWPFModel Model;

    public MainViewModel ViewModelMain()
    {
        return new(Model);
    }

    public CreateNewModViewModel ViewModelCreateNewMod()
    {
        return new(Model);
    }

    public ReadModViewModel? ViewModelReadMod(string id, out IsNotExistResult result)
    {
        result = Model.Database.Read(id, out var data);
        return result == IsNotExistResult.Successful ? new(Model, new(data)) : null;
    }

    public EditModViewModel? ViewModelEditMod(string id, out IsNotExistResult result)
    {
        result = Model.Database.Read(id, out var data);
        return result == IsNotExistResult.Successful ? new(Model, new(data)) : null;
    }

    public ChangeMinecraftVersionOfModViewModel? ChangeMinecraftVersionOfMod(EditableMinecraftModDTO mod)
    {
        return new(Model, mod);
    }
    public ChangeMinecraftVersionForUserViewModel? ChangeMinecraftVersionForUser()
    {
        return new(Model);
    }

    public void Dispose()
    {
        Model.Dispose();
    }

    public void SetModel(ModWPFModel model)
    {
        Model = model;
    }

}
