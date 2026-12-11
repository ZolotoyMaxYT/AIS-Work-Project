using BussinesLogic;
using Model;
using Shared;
using System.Configuration;

namespace View_Console;

public class ConsoleApp : IView
{
    #region IView
    public EntityVersion MinecraftVersion { get; set; } = new EntityVersion(TypeVersion.Release, 1, 7, 10);
    public bool IsOperationSucceeded { get; private set; } = false;

    public event Action RequestGetModList;
    public event Action RequestGetFullModList;
    public event EventHandler<MinecraftModDTO> RequestCreateNewMod;
    public event EventHandler<string> RequestDeleteMod;
    public event EventHandler<UpdateModEventArgs> RequestUpdateMod;
    public event EventHandler<string> RequestReadMod;
    public event EventHandler<string> RequestModListByTag;
    public event EventHandler<ChangeMinecraftVersionForModEventArgs> RequestChangeMinecraftVersionOfMod;
    public event EventHandler<EntityVersion> RequestChangeMinecraftVersionOfUser;
    public event EventHandler<string> RequestBanMod;
    public event EventHandler<string> RequestShadowBanMod;

    public void ShowMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write("[INFO]: ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(message);
    }

    public void ShowWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("[WARN]: ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(message);
    }

    public void ShowTagList(string[] tags)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"Tags: {string.Join(", ", tags)}");
    }

    public void ShowModList(MinecraftModDTO[] mods)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("---[ LIST OF MODS ]---");
        if (mods.Length == 0)
        {
            Console.WriteLine($" EMPTY");
        }
        else
        {
            for (int i = 0; i < mods.Length; i++)
            {
                if (mods[i].MinecraftVersion.IsCorrectFor(MinecraftVersion)) Console.ForegroundColor = ConsoleColor.White;
                else Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($" * {mods[i].ToString()}");
            }
        }
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("----------------------");
    }

    public void UpdateResult(bool result)
    {
        IsOperationSucceeded = result;
    }

    public void ShowMod(MinecraftModDTO mod)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("+---------------------");
        if (mod.Status == ModStatus.Banned)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"| BANNED [{mod.Id}] {mod.Name}");
            Console.ForegroundColor = ConsoleColor.White;
        }
        else Console.WriteLine($"| [{mod.Id}] {mod.Name}");
        Console.WriteLine("+-+-------------------");
        ConsoleOutputUtilities.PrintLines(mod.Description);
        Console.WriteLine("+-+-------------------");
        Console.WriteLine($"|-[Author]: {mod.Author}");
        Console.WriteLine($"|-[Version]: {mod.Version}");
        Console.WriteLine($"|-[Minecraft Version]: {mod.MinecraftVersion}");
        Console.WriteLine($"|-[Type]: {StringUtilities.GetString(mod.IsJavaMod, "Java mod", "Bedrock mod")}");
        Console.WriteLine($"|-[Rank]: {mod.Rank}");
        Console.WriteLine("+-+-------------------");
        Console.WriteLine("| Tags");
        Console.WriteLine("+-+-------------------");
        ConsoleOutputUtilities.PrintLines(mod.Tags);
        Console.WriteLine($"+---------------------");
    }

    public void ShowMinecraftVersion(EntityVersion version)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"Minecraft version: {version}");
    }

    #endregion

    public void Run()
    {
        int command = 0;
        while (true)
        {
            Console.Clear();
            ShowMinecraftVersion(MinecraftVersion);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Repository: {SimpleConfigModule.RepositoryType}");
            Console.WriteLine("--------[MENU]--------");
            Console.WriteLine("[1]: Get list of mods");
            Console.WriteLine("[2]: Create new mod");
            Console.WriteLine("[3]: Delete mod by ID");
            Console.WriteLine("[4]: Update mod by ID");
            Console.WriteLine("[5]: Read mod by ID");
            Console.WriteLine("[6]: Get all mods with tags");
            Console.WriteLine("[7]: Change Minecraft version of mod");
            Console.WriteLine("[8]: Change Minecraft version of user");
            Console.WriteLine("[9]: Ban mod");
            Console.WriteLine("[10]: Shadow ban mod");
            Console.WriteLine("---------------------");
            command = ConsoleInputUtilities.InputInt();
            switch (command)
            {
                case 1:
                    DoGetListMod();
                    break;
                case 2:
                    DoCreateNewMod();
                    break;
                case 3:
                    DoDeleteMod();
                    break;
                case 4:
                    DoUpdateMod();
                    break;
                case 5:
                    DoReadMod();
                    break;
                case 6:
                    DoGetListModByTag();
                    break;
                case 7:
                    DoChangeMinecraftVersionOfMod();
                    break;
                case 8:
                    DoChangeMinecraftVersionOfUser();
                    break;
                case 9:
                    DoBanMod();
                    break;
                case 10:
                    DoShadowBanMod();
                    break;
                default:
                    ShowWarning($"Undefined command ({command})!");
                    break;
            }
        }
    }

    #region Menu

    private void DoEndAction()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("\n - Press Enter to continue... ");
        Console.ReadLine();
    }

    private void DoGetListMod()
    {
        RequestGetModList?.Invoke();
        DoEndAction();
    }

    private void DoCreateNewMod()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string or empty) ID ]---");
        var id = ConsoleInputUtilities.InputStringOrNull();
        if (id is null)
        {
            DoEndAction();
            return;
        }

        MinecraftModDTO mod = new()
        {
            Id = id
        };

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string) NAME ]---");
        mod.Name = ConsoleInputUtilities.InputString();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (list of string) DESCRIPTION ]---");
        mod.Description = ConsoleInputUtilities.InputText();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string) AUTHOR ]---");
        mod.Author = ConsoleInputUtilities.InputString();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (version) VERSION ]---");
        mod.Version = ConsoleInputUtilities.InputVersion();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (version) FIRST MINECRAFT VERSION ]---");
        var mineVersionA = ConsoleInputUtilities.InputVersion();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (version) LAST MINECRAFT VERSION ]---");
        var mineVersionB = ConsoleInputUtilities.InputVersion();
        mod.MinecraftVersion = new(mineVersionA, mineVersionB);

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (bool) IS JAVA? ]---");
        mod.IsJavaMod = ConsoleInputUtilities.InputBool();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (int) RANK ]---");
        mod.Rank = ConsoleInputUtilities.InputInt();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (list of string) LIST OF TAGS ]---");
        mod.Tags = StringUtilities.StringList(ConsoleInputUtilities.InputText().Split('\n', StringSplitOptions.RemoveEmptyEntries));

        RequestCreateNewMod?.Invoke(this, mod);
        DoEndAction();
    }

    private void DoDeleteMod()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string or empty) ID ]---");
        var id = ConsoleInputUtilities.InputStringOrNull();
        if (id is null)
        {
            DoEndAction();
            return;
        }

        RequestDeleteMod?.Invoke(this, id);
        DoEndAction();
    }

    private void DoUpdateMod()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string or empty) ID ]---");
        var id = ConsoleInputUtilities.InputStringOrNull();
        if (id is null)
        {
            DoEndAction();
            return;
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string) NAME or empty space ]---");
        var name = ConsoleInputUtilities.InputStringOrNull();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (list of string) DESCRIPTION or empty space ]---");
        var description = ConsoleInputUtilities.InputTextOrNull();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string) AUTHOR or empty space ]---");
        var author = ConsoleInputUtilities.InputStringOrNull();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (version) VERSION or empty space ]---");
        var version = ConsoleInputUtilities.InputVersionOrNull();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (int) RANK or empty space ]---");
        var rank = ConsoleInputUtilities.InputIntOrNull();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (list of string) LIST OF TAGS or empty space ]---");
        var text = ConsoleInputUtilities.InputTextOrNull();

        RequestUpdateMod?.Invoke(this, new(id, name, description, author, version, rank, text?.Split('\n')));
        DoEndAction();
    }

    private void DoReadMod()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string or empty) ID ]---");
        var id = ConsoleInputUtilities.InputStringOrNull();
        if (id is null)
        {
            DoEndAction();
            return;
        }

        RequestReadMod?.Invoke(this, id);
        DoEndAction();
    }

    private void DoGetListModByTag()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string or empty) TAG ]---");
        var tag = ConsoleInputUtilities.InputStringOrNull();
        if (tag is null)
        {
            DoEndAction();
            return;
        }

        RequestModListByTag?.Invoke(this, tag);
        DoEndAction();
    }

    private void DoChangeMinecraftVersionOfMod()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string or empty) ID ]---");
        var id = ConsoleInputUtilities.InputStringOrNull();
        if (id is null)
        {
            DoEndAction();
            return;
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (version) FIRST MINECRAFT VERSION ]---");
        var verA = ConsoleInputUtilities.InputVersion();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (version) LAST MINECRAFT VERSION ]---");
        var verB = ConsoleInputUtilities.InputVersion();

        RequestChangeMinecraftVersionOfMod?.Invoke(this, new(id, new(verA, verB)));
        DoEndAction();
    }

    private void DoChangeMinecraftVersionOfUser()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (version) MINECRAFT VERSION ]---");
        var ver = ConsoleInputUtilities.InputVersionOrNull();

        if (ver is null)
        {
            DoEndAction();
            return;
        }

        RequestChangeMinecraftVersionOfUser?.Invoke(this, (EntityVersion)ver);
        DoEndAction();
    }

    private void DoBanMod()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string or empty) ID ]---");
        var id = ConsoleInputUtilities.InputStringOrNull();
        if (id is null)
        {
            DoEndAction();
            return;
        }

        RequestBanMod?.Invoke(this, id);
        DoEndAction();
    }

    private void DoShadowBanMod()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" ---[ (string or empty) ID ]---");
        var id = ConsoleInputUtilities.InputStringOrNull();
        if (id is null)
        {
            DoEndAction();
            return;
        }

        RequestShadowBanMod?.Invoke(this, id);
        DoEndAction();
    }
    #endregion
}
