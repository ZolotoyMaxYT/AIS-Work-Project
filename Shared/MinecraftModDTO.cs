using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared;

public class MinecraftModDTO
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "[NO NAME]";
    public string Description { get; set; } = "";
    public string Author { get; set; } = "[NO NAME]";

    public EntityVersion Version { get; set; } = new(TypeVersion.Alpha, 1, 0, 0);

    public ModMinecraftVersion MinecraftVersion { get; set; } = new(new(TypeVersion.Alpha, 1, 0, 0), new(TypeVersion.Alpha, 1, 0, 0));

    /// <summary>
    /// true is java, false is bedrock
    /// </summary>
    public bool IsJavaMod { get; set; } = true;
    public int Rank { get; set; } = 0;
    public string[] Tags { get; set; } = [];
    public ModStatus Status { get; set; } = ModStatus.Active;


    public MinecraftModDTO(string id, string name, string description, string author, EntityVersion version, ModMinecraftVersion minecraftVersion, bool isJavaMod, int rank, string[] tags, ModStatus status)
    {
        Id = id;
        Name = name;
        Description = description;
        Author = author;
        Version = version;
        MinecraftVersion = minecraftVersion;
        IsJavaMod = isJavaMod;
        Rank = rank;
        Tags = tags;
        Status = status;
    }
    public MinecraftModDTO(MinecraftMod mod)
    {
        Id = mod.Id;
        Name = mod.Name;
        Description = mod.Description;
        Author = mod.Author;
        Version = mod.Version;
        MinecraftVersion = mod.MinecraftVersion;
        IsJavaMod = mod.IsJavaMod;
        Rank = mod.Rank;
        Tags = mod.Tags.Split('\n');
        Status = mod.Status;
    }
    public MinecraftModDTO() { }

    /// <summary>
    /// Get mod as string
    /// </summary>
    public override string ToString()
    {
        string prefix = Status == ModStatus.Banned ? "[BAN] " : "";
        string type = IsJavaMod ? "JAVA" : "BEDROCK";
        return $"{prefix}{type} [{Id}] \"{Name}\" {Version} by {Author} [{MinecraftVersion}]";
    }
}
