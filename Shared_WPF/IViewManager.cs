using Shared_WPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared_WPF;

/// <summary>
/// Create and control Views WPF
/// </summary>
public interface IViewManager
{

    /// <summary>
    /// Generic fabric for creating Views with ViewModels
    /// </summary>
    /// <typeparam name="TViewModel">ViewModel type</typeparam>
    /// <typeparam name="TView">View type</typeparam>
    /// <param name="viewModel">ViewModel</param>
    /// <returns>WPF View</returns>
    /// <exception cref="ArgumentNullException">ViewModel is null</exception>
    public TView CreateWindow<TViewModel, TView>(TViewModel viewModel) where TViewModel : BaseViewModel where TView : BaseView, new();

    /// <summary>
    /// Fabric for creating View: Main
    /// </summary>
    /// <param name="viewModel">ViewModel of View</param>
    /// <returns>WPF View</returns>
    /// <exception cref="ArgumentNullException">ViewModel is null</exception>
    public BaseView ViewMain(MainViewModel viewModel);

    /// <summary>
    /// Fabric for creating View: EditMod
    /// </summary>
    /// <param name="viewModel">ViewModel of View</param>
    /// <returns>WPF View</returns>
    /// <exception cref="ArgumentNullException">ViewModel is null</exception>
    public BaseView ViewEdit(EditModViewModel viewModel);

    /// <summary>
    /// Fabric for creating View: ReadMod
    /// </summary>
    /// <param name="viewModel">ViewModel of View</param>
    /// <returns>WPF View</returns>
    /// <exception cref="ArgumentNullException">ViewModel is null</exception>
    public BaseView ViewRead(ReadModViewModel viewModel);

    /// <summary>
    /// Fabric for creating View: CreateNewMod
    /// </summary>
    /// <param name="viewModel">ViewModel of View</param>
    /// <returns>WPF View</returns>
    /// <exception cref="ArgumentNullException">ViewModel is null</exception>
    public BaseView ViewCreateNew(CreateNewModViewModel viewModel);

    /// <summary>
    /// Fabric for creating View: ChangeMinecraftVersionOfModView
    /// </summary>
    /// <param name="viewModel">ViewModel of View</param>
    /// <returns>WPF View</returns>
    /// <exception cref="ArgumentNullException">ViewModel is null</exception>
    public BaseView ViewChangeMinecraftVersionOfMod(ChangeMinecraftVersionOfModViewModel viewModel);

    /// <summary>
    /// Fabric for creating View: ChangeMinecraftVersionForUserView
    /// </summary>
    /// <param name="viewModel">ViewModel of View</param>
    /// <returns>WPF View</returns>
    /// <exception cref="ArgumentNullException">ViewModel is null</exception>
    public BaseView ViewChangeMinecraftVersionForUser(ChangeMinecraftVersionForUserViewModel viewModel);
}
