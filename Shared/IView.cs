

using Model;

namespace Shared;

/// <summary>
/// Interface of view layer for MVP <br/>
/// It translates user actions into events related to model requests.
/// </summary>
public interface IView
{
    /// <summary>
    /// Minecraft Version of User
    /// </summary>
    public EntityVersion MinecraftVersion { get; set; }

    #region Events

    /// <summary>
    /// Request: Mod list
    /// </summary>
    event Action RequestGetModList;

    /// <summary>
    /// Request: Full mod list
    /// </summary>
    event Action RequestGetFullModList;

    /// <summary>
    /// Request: Create new mod
    /// </summary>
    event EventHandler<MinecraftModDTO> RequestCreateNewMod;

    /// <summary>
    /// Request: Delete mod
    /// </summary>
    event EventHandler<string> RequestDeleteMod;

    /// <summary>
    /// Request: Update mod
    /// </summary>
    event EventHandler<UpdateModEventArgs> RequestUpdateMod;

    /// <summary>
    /// Request: Read mod
    /// </summary>
    event EventHandler<string> RequestReadMod;

    /// <summary>
    /// Request: Change minecraft version of mod
    /// </summary>
    event EventHandler<ChangeMinecraftVersionForModEventArgs> RequestChangeMinecraftVersionOfMod;

    /// <summary>
    /// Request: Change minecraft version of user
    /// </summary>
    event EventHandler<EntityVersion> RequestChangeMinecraftVersionOfUser;

    /// <summary>
    /// Request: Mod list by tag
    /// </summary>
    event EventHandler<string> RequestModListByTag;

    /// <summary>
    /// Request: Ban mod
    /// </summary>
    event EventHandler<string> RequestBanMod;

    /// <summary>
    /// Request: Shadow ban mod
    /// </summary>
    event EventHandler<string> RequestShadowBanMod;

    #endregion

    /// <summary>
    /// Show info of mod
    /// </summary>
    /// <param name="mod">mod</param>
    void ShowMod(MinecraftModDTO mod);
    /// <summary>
    /// Show array of mod
    /// </summary>
    /// <param name="mods">Array of mods</param>
    /// <param name="minecraftVersion">Version of minecraft</param>
    void ShowModList(MinecraftModDTO[] mods);

    /// <summary>
    /// Show tags for user
    /// </summary>
    /// <param name="message">Array of tags</param>
    void ShowTagList(string[] tags);

    /// <summary>
    /// Show message for user
    /// </summary>
    /// <param name="message">Message for user</param>
    void ShowMessage(string message);

    /// <summary>
    /// Show warning for user
    /// </summary>
    /// <param name="message">Message for user</param>
    void ShowWarning(string message);

    /// <summary>
    /// Show minecraft version
    /// </summary>
    /// <param name="version">Version of minecraft</param>
    void ShowMinecraftVersion(EntityVersion version);

    /// <summary>
    /// Start View
    /// </summary>
    void Run();

    /// <summary>
    /// Update result for IView
    /// </summary>
    /// <param name="result"></param>
    void UpdateResult(bool result);
}
