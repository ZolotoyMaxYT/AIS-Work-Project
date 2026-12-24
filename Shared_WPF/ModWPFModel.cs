using BussinesLogic;
using Model;
using Ninject;

namespace Shared_WPF;

public class ModWPFModel
{
    private readonly IKernel _kernel;
    private readonly IModDatabase _database;
    private readonly IViewModelManager _viewModelManager;
    private readonly IViewManager _viewManager;
    private EntityVersion _minecraftVersion = new(TypeVersion.Release, 1, 7, 10);

    public Action OnMinecraftVersionChange;

    public ModWPFModel(IViewManager viewManager, IViewModelManager viewModelManager)
    {
        _viewManager = viewManager;
        _viewModelManager = viewModelManager;
        _viewModelManager.SetModel(this);
        _kernel = new StandardKernel(new SimpleConfigModule());
        try
        {
            _database = _kernel.Get<IModDatabase>();
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    /// <summary>
    /// Dispose database
    /// </summary>
    public void Dispose()
    {
        _kernel.Dispose();
    }

    public IKernel Kernel { get => _kernel; }
    public IModDatabase Database { get => _database; }
    public EntityVersion MinecraftVersion { 
        get => _minecraftVersion; 
        set 
        { 
            _minecraftVersion = value;
            OnMinecraftVersionChange?.Invoke();
        }
    }
    public IViewModelManager ViewModelManager { get => _viewModelManager; }
    public IViewManager ViewManager { get => _viewManager; }
}
