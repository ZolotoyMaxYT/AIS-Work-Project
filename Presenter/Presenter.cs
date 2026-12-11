using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.DirectoryServices;

namespace Presenter;

/// <summary>
/// PresenterLayer for MVP <br/>
/// Connect View and Model
/// </summary>
public class Presenter
{
    /// <summary>
    /// Model of MVP
    /// </summary>
    private readonly IModel Model;
    /// <summary>
    /// View of MVP (Console | WinForms)
    /// </summary>
    private readonly IView View;

    public Presenter(IModel model, IView view)
    {
        Model = model;
        View = view;

        Subscribe();
    }

    /// <summary>
    /// Subscribe events of Model and View
    /// </summary>
    private void Subscribe()
    {
        // Подписка модели
        Model.OnOperationFailed += OnOperationFailed;
        Model.OnBasicOperationSucceeded += OnBasicOperationSucceeded;
        Model.OnModResultOperationSucceeded += OnModResultOperationSucceeded;
        Model.OnModListResultOperationSucceeded += OnModListResultOperationSucceeded;
        Model.OnTagListOperationSucceeded += OnTagListOperationSucceeded;

        // Подписка вьюхи
        View.RequestCreateNewMod += OnRequestCreateNewMod;
        View.RequestDeleteMod += OnRequestDeleteMod;
        View.RequestUpdateMod += OnRequestUpdateMod;
        View.RequestReadMod += OnRequestReadMod;
        View.RequestBanMod += OnRequestBanMod;
        View.RequestShadowBanMod += OnRequestShadowBanMod;
        View.RequestChangeMinecraftVersionOfMod += OnRequestChangeMinecraftVersionOfMod;
        View.RequestChangeMinecraftVersionOfUser += OnRequestChangeMinecraftVersionOfUser;
        View.RequestGetModList += OnRequestGetModList;
        View.RequestGetFullModList += OnRequestGetFullModList;
        View.RequestModListByTag += RequestModListByTag;
    }

    #region Model
    private void OnOperationFailed(string e)
    {
        View.ShowWarning(e);
        View.UpdateResult(false);
    }

    private void OnBasicOperationSucceeded(string e)
    {
        View.ShowMessage(e);
        View.UpdateResult(true);
    }

    private void OnModResultOperationSucceeded(MinecraftModDTO e)
    {
        View.ShowMod(e);
        View.UpdateResult(true);
    }

    private void OnModListResultOperationSucceeded(MinecraftModDTO[] e)
    {
        View.ShowModList(e);
        View.UpdateResult(true);
    }

    private void OnTagListOperationSucceeded(string[] e)
    {
        View.ShowTagList(e);
        View.UpdateResult(true);
    }
    #endregion

    #region View

    private void OnRequestGetModList()
    {
        Model.TryGetAll();
    }
    private void OnRequestGetFullModList()
    {
        Model.TryGetAll();
    }
    private void OnRequestCreateNewMod(object? sender, MinecraftModDTO mod)
    {
        Model.TryCreate(mod.Id, mod.Name, mod.Description, mod.Author, mod.Version, mod.MinecraftVersion, mod.IsJavaMod, mod.Rank, mod.Tags);
    }
    private void OnRequestDeleteMod(object? sender, string id)
    {
        Model.TryDelete(id);
    }
    private void OnRequestUpdateMod(object? sender, UpdateModEventArgs mod)
    {
        Model.TryUpdate(mod.Id, mod.Name, mod.Description, mod.Author, mod.Version, mod.Rank, mod.Tags);
    }
    private void OnRequestReadMod(object? sender, string id)
    {
        Model.TryRead(id);
    }
    private void OnRequestBanMod(object? sender, string id)
    {
        Model.TryBan(id);
    }
    private void OnRequestShadowBanMod(object? sender, string id)
    {
        Model.TryShadowBan(id);
    }
    private void OnRequestChangeMinecraftVersionOfMod(object? sender, ChangeMinecraftVersionForModEventArgs args)
    {
        Model.TryChangeMinecraftVersionOfMod(args.Id, args.Version);
    }
    private void OnRequestChangeMinecraftVersionOfUser(object? sender, EntityVersion version)
    {
        View.UpdateResult(true);
        View.MinecraftVersion = version;
    }
    private void RequestModListByTag(object? sender, string tag)
    {
        Model.TryGetAllModsWithTag(tag);
    }

    #endregion

    /// <summary>
    /// Start App
    /// </summary>
    public void Start()
    {
        View.Run();
    }
}
