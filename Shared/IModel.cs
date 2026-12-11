using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared;

/// <summary>
/// Interface of model layer for MVP <br/>
/// Contains business functions and the events that result from their operation.
/// </summary>
public interface IModel
{
    #region Actions
    /// <summary>
    /// Called when the operation is successfully completed <br/>
    /// Transmits the list of strings.
    /// </summary>
    event Action<MinecraftModDTO[]> OnModListResultOperationSucceeded;

    /// <summary>
    /// Called when the operation is successfully completed <br/>
    /// Transmits the current mod data.
    /// </summary>
    event Action<MinecraftModDTO> OnModResultOperationSucceeded;

    /// <summary>
    /// Called when the operation is successfully completed <br/>
    /// Transmits the array of tags.
    /// </summary>
    public event Action<string[]>? OnTagListOperationSucceeded;

    /// <summary>
    /// Called when the operation is successfully completed <br/>
    /// Transmits the string of result.
    /// </summary>
    event Action<string> OnBasicOperationSucceeded;

    /// <summary>
    /// Called when there is a validation error, a missing record, or an operation failure <br/>
    /// Transmits the description of error.
    /// </summary>
    event Action<string> OnOperationFailed;

    #endregion Actions

    #region ModList

    /// <summary>
    /// Try get all active and banned mods <br/>
    /// Call events: <br/>
    ///  * <see cref="OnModListResultOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    void TryGetAll();

    /// <summary>
    /// Try get all mods
    /// Call events: <br/>
    ///  * <see cref="OnModListResultOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    void TryGetAllMods();

    #endregion ModList

    #region CRUD

    /// <summary>
    /// Try create a new mod <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful (text) <br/>
    ///  * <see cref="OnModListResultOperationSucceeded"/> - is successful (list of mods) <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    /// <param name="name">Name of mod</param>
    /// <param name="description">Description of mod</param>
    /// <param name="author">Author of mod</param>
    /// <param name="version">Version of mod</param>
    /// <param name="minecraftVersion">Range of Minecraft's versions</param>
    /// <param name="isJavaMod">is java mod? else bedrock mod</param>
    /// <param name="rank">Rank of mod</param>
    /// <param name="tags">List of mod's tags</param>
    void TryCreate(string id, string name, string description, string author, EntityVersion version, ModMinecraftVersion minecraftVersion, bool isJavaMod, int rank, string[] tags);

    /// <summary>
    /// Try delete a mod by id <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful (text) <br/>
    ///  * <see cref="OnModListResultOperationSucceeded"/> - is successful (list of mods) <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    void TryDelete(string id);

    /// <summary>
    /// Try update a mod <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful (text) <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    /// <param name="name">Name of mod</param>
    /// <param name="description">Description of mod</param>
    /// <param name="author">Author of mod</param>
    /// <param name="version">Version of mod</param>
    /// <param name="rank">Rank of mod</param>
    /// <param name="tags">List of mod's tags</param>
    void TryUpdate(string id, string? name = null, string? description = null, string? author = null, EntityVersion? version = null, int? rank = null, string[]? tags = null);

    /// <summary>
    /// Try read a mod by id <br/>
    /// Call events: <br/>
    ///  * <see cref="OnModResultOperationSucceeded"/> - is successful (mod data) <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    void TryRead(string id);

    #endregion CRUD

    #region TagManager

    /// <summary>
    /// Try get tag list of mods <br/>
    /// Call events: <br/>
    ///  * <see cref="OnModListResultOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    void TryGetTagList(string id);


    /// <summary>
    /// Try update tags <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    /// <param name="tags">new tags of mod</param>
    void TryUpdateTagList(string id, string[] tags);

    /// <summary>
    /// Try get list of mods with tag <br/>
    /// Call events: <br/>
    ///  * <see cref="OnModListResultOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="tag">tag</param>
    void TryGetAllModsWithTag(string tag);

    #endregion

    #region BanManager

    /// <summary>
    /// Try ban a mod by id <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    void TryBan(string id);

    /// <summary>
    /// Try shadow ban a mod by id <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    void TryShadowBan(string id);

    /// <summary>
    /// Try get status of mod by id (is ban, shadow ban or active) <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    void TryGetStatus(string id);

    #endregion

    #region Other

    /// <summary>
    /// Try get string of mod <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    void TryGetStringMod(string id);

    /// <summary>
    /// Try change minecraft version of mod <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    /// <param name="version">Version of minecraft</param>
    void TryChangeMinecraftVersionOfMod(string id, ModMinecraftVersion version);

    /// <summary>
    /// Try check minecraft version for mod <br/>
    /// Call events: <br/>
    ///  * <see cref="OnBasicOperationSucceeded"/> - is successful <br/>
    ///  * <see cref="OnOperationFailed"/> - is fail
    /// </summary>
    /// <param name="id">id of mod</param>
    /// <param name="version">Version of minecraft</param>
    void TryCheckMinecraftVersionForMod(string id, EntityVersion version);

    #endregion Other
}

