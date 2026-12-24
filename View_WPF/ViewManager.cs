using Shared;
using Shared_WPF;
using Shared_WPF.ViewModels;
using System.Windows;
using View_WPF.Views;

namespace View_WPF;

/// <summary>
/// Create and control Views WPF
/// </summary>
public sealed class ViewManager : IViewManager
{
    public TView CreateWindow<TViewModel, TView>(TViewModel viewModel)   where TViewModel : BaseViewModel     where TView : BaseView, new()
    {
        if (viewModel == null) throw new ArgumentNullException(nameof(viewModel));
        var view = new TView() { DataContext = viewModel };
        viewModel.Close = view.Close;
        return view;
    }

    public BaseView ViewMain(MainViewModel viewModel)
    {
        return CreateWindow<MainViewModel, MainWindow>(viewModel);
    }
    public BaseView ViewEdit(EditModViewModel viewModel)
    {
        return CreateWindow<EditModViewModel, EditModView>(viewModel);
    }
    public BaseView ViewCreateNew(CreateNewModViewModel viewModel)
    {
        return CreateWindow<CreateNewModViewModel, CreateNewModView>(viewModel);
    }

    public BaseView ViewRead(ReadModViewModel viewModel)
    {
        return CreateWindow<ReadModViewModel, ReadModView>(viewModel);
    }

    public BaseView ViewChangeMinecraftVersionOfMod(ChangeMinecraftVersionOfModViewModel viewModel)
    {
        return CreateWindow<ChangeMinecraftVersionOfModViewModel, ChangeMinecraftVersionOfModView>(viewModel);
    }

    public BaseView ViewChangeMinecraftVersionForUser(ChangeMinecraftVersionForUserViewModel viewModel)
    {
        return CreateWindow<ChangeMinecraftVersionForUserViewModel, ChangeMinecraftVersionForUserView>(viewModel);
    }
}
