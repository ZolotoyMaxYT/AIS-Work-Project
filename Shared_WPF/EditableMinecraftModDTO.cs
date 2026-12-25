using Model;
using Shared;
using System.ComponentModel;

namespace Shared_WPF;

/// <summary>
/// WPF DTO with PropertyChanged Notify
/// </summary>
public class EditableMinecraftModDTO : INotifyPropertyChanged
{
    /// <summary>
    /// PropertyChanged Event
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    // Region of PropertyChange(...) for every types
    #region PROP
    /// <summary>
    /// Call every time, when Binding property is changed. Short version for { set => ... }
    /// </summary>
    /// <param name="field">ref of property</param>
    /// <param name="value">new value</param>
    /// <param name="propertyName">name of property</param>
    public void PropertyChange(ref string field, string value, string propertyName = "")
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    /// <summary>
    /// Call every time, when Binding property is changed. Short version for { set => ... }
    /// </summary>
    /// <param name="field">ref of property</param>
    /// <param name="value">new value</param>
    /// <param name="propertyName">name of property</param>
    public void PropertyChange(ref string[] field, string[] value, string propertyName = "")
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    /// <summary>
    /// Call every time, when Binding property is changed. Short version for { set => ... }
    /// </summary>
    /// <param name="field">ref of property</param>
    /// <param name="value">new value</param>
    /// <param name="propertyName">name of property</param>
    public void PropertyChange(ref bool field, bool value, string propertyName = "")
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    /// <summary>
    /// Call every time, when Binding property is changed. Short version for { set => ... }
    /// </summary>
    /// <param name="field">ref of property</param>
    /// <param name="value">new value</param>
    /// <param name="propertyName">name of property</param>
    public void PropertyChange(ref int field, int value, string propertyName = "")
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    /// <summary>
    /// Call every time, when Binding property is changed. Short version for { set => ... }
    /// </summary>
    /// <param name="field">ref of property</param>
    /// <param name="value">new value</param>
    /// <param name="propertyName">name of property</param>
    public void PropertyChange(ref EntityVersion field, EntityVersion value, string propertyName = "")
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    /// <summary>
    /// Call every time, when Binding property is changed. Short version for { set => ... }
    /// </summary>
    /// <param name="field">ref of property</param>
    /// <param name="value">new value</param>
    /// <param name="propertyName">name of property</param>
    public void PropertyChange(ref ModMinecraftVersion field, ModMinecraftVersion value, string propertyName = "")
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    /// <summary>
    /// Call every time, when Binding property is changed. Short version for { set => ... }
    /// </summary>
    /// <param name="field">ref of property</param>
    /// <param name="value">new value</param>
    /// <param name="propertyName">name of property</param>
    public void PropertyChange(ref ModStatus field, ModStatus value, string propertyName = "")
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    #endregion

    private string id;
    private string name;
    private string description;
    private string author;
    private EntityVersion version;
    private ModMinecraftVersion minecraftVersion;
    private bool isJava;
    private int rank;
    private string[] tags;
    private ModStatus status;

    public EditableMinecraftModDTO(string id, string name, string description, string author, EntityVersion version, ModMinecraftVersion minecraftVersion, bool isJava, int rank, string[] tags, ModStatus status)
    {
        this.id = id;
        this.name = name;
        this.description = description;
        this.author = author;
        this.version = version;
        this.minecraftVersion = minecraftVersion;
        this.isJava = isJava;
        this.rank = rank;
        this.tags = tags;
        this.status = status;
    }
    public EditableMinecraftModDTO(MinecraftModDTO mod)
    {
        this.id = mod.Id;
        this.name = mod.Name;
        this.author = mod.Author;
        this.description = mod.Description;
        this.isJava = mod.IsJavaMod;
        this.rank = mod.Rank;
        this.version = mod.Version;
        this.minecraftVersion = mod.MinecraftVersion;
        this.tags = mod.Tags;
        this.status = mod.Status;
    }
    public EditableMinecraftModDTO()
    {
        this.id = "";
        this.name = "";
        this.author = "";
        this.description = "";
        this.isJava = true;
        this.rank = 100;
        this.version = new();
        this.minecraftVersion = new();
        this.tags = [];
    }

    /// <summary>
    /// Update ModDTO (saved ref)
    /// </summary>
    /// <param name="mod">data</param>
    public void Update(MinecraftModDTO mod)
    {
        this.Id = mod.Id;
        this.Name = mod.Name;
        this.Author = mod.Author;
        this.Description = mod.Description;
        this.IsJavaMod = mod.IsJavaMod;
        this.Rank = mod.Rank;
        this.Version = mod.Version;
        this.MinecraftVersion = mod.MinecraftVersion;
        this.Tags = mod.Tags;
        this.Status = mod.Status;
    }

    public string Id {
        get => id;
        set => PropertyChange(ref id, value, nameof(Id));
    }
    public string Name
    {
        get => name;
        set => PropertyChange(ref name, value, nameof(Name));
    }
    public string Author
    {
        get => author;
        set => PropertyChange(ref author, value, nameof(Author));
    }
    public string Description
    {
        get => description;
        set => PropertyChange(ref description, value, nameof(Description));
    }
    public bool IsJavaMod
    {
        get => isJava;
        set => PropertyChange(ref isJava, value, nameof(IsJavaMod));
    }
    public int Rank
    {
        get => rank;
        set => PropertyChange(ref rank, value, nameof(Rank));
    }
    public EntityVersion Version
    {
        get => version;
        set => PropertyChange(ref version, value, nameof(Version));
    }
    public ModMinecraftVersion MinecraftVersion
    {
        get => minecraftVersion;
        set => PropertyChange(ref minecraftVersion, value, nameof(MinecraftVersion));
    }
    public string[] Tags
    {
        get => tags;
        set => PropertyChange(ref tags, value, nameof(Tags));
    }
    public ModStatus Status
    {
        get => status;
        set => PropertyChange(ref status, value, nameof(Status));
    }

    /// <summary>
    /// Get mod as string
    /// </summary>
    public override string ToString()
    {
        string prefix = Status switch
        {
            ModStatus.Active => "",
            ModStatus.Banned => "[BAN] ",
            ModStatus.ShadowBanned => "[SHADOW] ",
            _ => "[ERROR] "
        };
        string type = IsJavaMod ? "JAVA" : "BEDROCK";
        return $"{prefix}{type} [{Id}] \"{Name}\" {Version} by {Author} [{MinecraftVersion}]";
    }

    /// <summary>
    /// Formating mod's ID for minecraft's version 
    /// </summary>
    /// <param name="id">id of mod</param>
    /// <param name="minecraftVersion">version of minecraft</param>
    /// <returns></returns>
    public static string FormatID(string id, EntityVersion minecraftVersion)
    {
        if (minecraftVersion < new EntityVersion(TypeVersion.Beta, 1, 0, 0))
        {
            return id.ToLower();
        }
        if (minecraftVersion < new EntityVersion(TypeVersion.Release, 1, 0, 0))
        {
            return id.ToUpper();
        }
        return id;
    }
}
