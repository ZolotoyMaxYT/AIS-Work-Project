using BussinesLogic;
using Shared_WPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared_WPF;

/// <summary>
/// Create and control ViewModels WPF
/// </summary>
public interface IViewModelManager
{
    /// <summary>
    /// Create view model: Main
    /// </summary>
    /// <returns>ViewModel</returns>
    public MainViewModel ViewModelMain();

    /// <summary>
    /// Create view model: CreateNewMod
    /// </summary>
    /// <returns>ViewModel</returns>
    public CreateNewModViewModel ViewModelCreateNewMod();

    /// <summary>
    /// Create view model: EditModViewModel
    /// </summary>
    /// <param name="id">Id of mod</param>
    /// <param name="result">Status of VM, check <see cref="IsNotExistResult"/></param>
    /// <returns>ViewModel</returns>
    public EditModViewModel? ViewModelEditMod(string id, out IsNotExistResult result);

    /// <summary>
    /// Create view model: ReadModViewModel
    /// </summary>
    /// <param name="id">Id of mod</param>
    /// <param name="result">Status of VM, check <see cref="IsNotExistResult"/></param>
    /// <returns>ViewModel</returns>
    public ReadModViewModel? ViewModelReadMod(string id, out IsNotExistResult result);

    /// <summary>
    /// Create view model: ChangeMinecraftVersionOfMod
    /// </summary>
    /// <param name="mod">Mod data</param>
    /// <returns>ViewModel</returns>
    public ChangeMinecraftVersionOfModViewModel? ChangeMinecraftVersionOfMod(EditableMinecraftModDTO mod);

    /// <summary>
    /// Create view model: ChangeMinecraftVersionForUser
    /// </summary>
    /// <param name="mod">Mod data</param>
    /// <returns>ViewModel</returns>
    public ChangeMinecraftVersionForUserViewModel? ChangeMinecraftVersionForUser();

    /// <summary>
    /// Dispose ViewModel
    /// </summary>
    public void Dispose();

    /// <summary>
    /// Set Model of MVVM WPF
    /// </summary>
    /// <param name="model">New model</param>
    public void SetModel(ModWPFModel model);
}
