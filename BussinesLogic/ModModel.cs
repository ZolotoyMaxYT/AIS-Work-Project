using Model;
using Shared;

namespace BussinesLogic;

public class ModModel : IModel
{
    private IModDatabase ModDatabase;

    public ModModel(IModDatabase modDatabase)
    {
        ModDatabase = modDatabase;
    }

    #region Actions
    public event Action<MinecraftModDTO[]>? OnModListResultOperationSucceeded;
    public event Action<MinecraftModDTO>? OnModResultOperationSucceeded;
    public event Action<string[]>? OnTagListOperationSucceeded;
    public event Action<string>? OnBasicOperationSucceeded;
    public event Action<string>? OnOperationFailed;
    #endregion

    #region ModList

    public void TryGetAll()
    {
        var result = ModDatabase.GetListOfMods(ModDatabase.GetListOfIDMods());
        OnModListResultOperationSucceeded?.Invoke(result);
    }

    public void TryGetAllMods()
    {
        var result = ModDatabase.GetListOfMods(ModDatabase.GetFullListOfIDMods());
        OnModListResultOperationSucceeded?.Invoke(result);
    }

    #endregion ModList

    #region CRUD

    public void TryCreate(string id, string name, string description, string author, EntityVersion version, ModMinecraftVersion minecraftVersion, bool isJavaMod, int rank, string[] tags)
    {
        var result = ModDatabase.Create(id, name, description, author, version, minecraftVersion, isJavaMod, rank, tags);
        switch (result)
        {
            case IsExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsExistResult.IsExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is already exist!");
                break;
            case IsExistResult.Successful:
                OnBasicOperationSucceeded?.Invoke("Mod was successfully created!");
                break;
        }
    }

    public void TryDelete(string id)
    {
        var result = ModDatabase.Delete(id);
        switch (result)
        {
            case IsNotExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotExistResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotExistResult.Successful:
                OnBasicOperationSucceeded?.Invoke("Mod was successfully deleted!");
                break;
        }
    }

    public void TryUpdate(string id, string? name = null, string? description = null, string? author = null, EntityVersion? version = null, int? rank = null, string[]? tags = null)
    {
        var result = ModDatabase.Update(id, name, description, author, version, rank, tags);
        switch (result)
        {
            case IsNotExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotExistResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotExistResult.Successful:
                OnBasicOperationSucceeded?.Invoke("Mod was successfully updated!");
                break;
        }
    }

    public void TryRead(string id)
    {
        var result = ModDatabase.Read(id, out var data);
        switch (result)
        {
            case IsNotExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotExistResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotExistResult.Successful:
                OnModResultOperationSucceeded?.Invoke(data);
                break;
        }
    }

    #endregion CRUD

    #region TagManager
    public void TryGetTagList(string id)
    {
        var result = ModDatabase.TagManager.GetAllTags(id, out var data);
        switch (result)
        {
            case IsNotExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotExistResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotExistResult.Successful:
                OnTagListOperationSucceeded?.Invoke(data);
                break;
        }
    }

    public void TryUpdateTagList(string id, string[] tags)
    {
        var result = ModDatabase.CRUDManager.Update(id, tags: tags);
        switch (result)
        {
            case IsNotExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotExistResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotExistResult.Successful:
                OnBasicOperationSucceeded?.Invoke("Tags of mod is updated!");
                break;
        }
    }

    public void TryGetAllModsWithTag(string tag)
    {
        var result = ModDatabase.TagManager.GetAllModsWithTag(tag, out string[] data);
        switch (result)
        {
            case IsNotExistBasicResult.IsNotExist:
                OnOperationFailed?.Invoke($"Tag \"{tag}\" is not exist!");
                break;
            case IsNotExistBasicResult.Successful:
                OnModListResultOperationSucceeded?.Invoke(ModDatabase.GetListOfMods(data));
                break;
        }
    }

    #endregion

    #region BanManager

    public void TryBan(string id)
    {
        var result = ModDatabase.BanManager.BanMod(id);
        switch (result)
        {
            case IsBanResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsBanResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsBanResult.IsBan:
                OnOperationFailed?.Invoke("Mod [{id}] is already banned!");
                break;
            case IsBanResult.Successful:
                OnBasicOperationSucceeded?.Invoke("Mod was successfully banned!");
                break;
        }
    }

    public void TryShadowBan(string id)
    {
        var result = ModDatabase.BanManager.ShadowBan(id);
        switch (result)
        {
            case IsBanResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsBanResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsBanResult.IsBan:
                OnOperationFailed?.Invoke("Mod [{id}] is already shadow banned!");
                break;
            case IsBanResult.Successful:
                OnBasicOperationSucceeded?.Invoke("Mod was successfully shadow banned!");
                break;
        }
    }

    public void TryGetStatus(string id)
    {
        var result = ModDatabase.BanManager.CheckStatusMod(id, out ModStatus status);
        switch (result)
        {
            case IsNotExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotExistResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotExistResult.Successful:
                OnBasicOperationSucceeded?.Invoke($"Mod [{id}] is {status switch
                {
                    ModStatus.Active => "an active mod",
                    ModStatus.Banned => "a banned mod",
                    ModStatus.ShadowBanned => "a shadow banned mod",
                    _ => $"ERROR( {status} )" // In a normal situation, an impossible error.
                }}!");
                break;
        }
    }

    #endregion

    #region Other

    public void TryGetStringMod(string id)
    {

        var result = ModDatabase.BasicModDatabase.GetStringMod(id, out string data);
        switch (result)
        {
            case IsNotExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotExistResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotExistResult.Successful:
                OnBasicOperationSucceeded?.Invoke(data);
                break;
        }
    }

    public void TryChangeMinecraftVersionOfMod(string id, ModMinecraftVersion version)
    {
        var result = ModDatabase.MinecraftVersionManager.ChangeMinecraftVersionForMod(id, version, out string data);
        switch (result)
        {
            case IsNotCorrectVersionResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotCorrectVersionResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotCorrectVersionResult.NoCorrectVersion:
                OnOperationFailed?.Invoke($"Version [{version}] is not correct!");
                break;
            case IsNotCorrectVersionResult.Successful:
                if (id == data)     OnBasicOperationSucceeded?.Invoke($"Minecraft version of mod [{id}] is updated!");
                else                OnBasicOperationSucceeded?.Invoke($"Minecraft version of mod [{id}] is updated!\nId of mod [{id}] is now [{data}]");
                break;
        }
    }

    public void TryCheckMinecraftVersionForMod(string id, EntityVersion version)
    {
        var result = ModDatabase.MinecraftVersionManager.IsCorrectForMinecraftVersion(id, version, out bool res);
        switch (result)
        {
            case IsNotExistResult.NotID:
                OnOperationFailed?.Invoke($"\"{id}\" is not correct ID!");
                break;
            case IsNotExistResult.IsNotExist:
                OnOperationFailed?.Invoke($"Mod [{id}] is not exist!");
                break;
            case IsNotExistResult.Successful:
                if (res)    OnBasicOperationSucceeded?.Invoke($"Mod [{id}] is suitable for version {version}!");
                else        OnBasicOperationSucceeded?.Invoke($"Mod [{id}] is not suitable for version {version}!");
                break;
        }
    }


    #endregion Other
}
