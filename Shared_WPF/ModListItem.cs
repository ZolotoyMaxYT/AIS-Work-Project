using System.ComponentModel;
using System.Windows.Input;

namespace Shared_WPF;

public class ModListItem : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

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
    public void PropertyChange(ref bool field, bool value, string propertyName = "")
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private string title;
    private string tags;
    private string id;
    private bool isCorrectVersion;

    public ModListItem(string id, string title, string tags, bool isCorrectVersion)
    {
        this.id = id;
        this.title = title;
        this.tags = tags;
        this.isCorrectVersion = isCorrectVersion;
    }

    public string Title
    {
        get => IsCorrectVersion ? title : $"[!] {title}";
        set => PropertyChange(ref title, value, nameof(Title));
    }
    public string Tags
    {
        get => tags;
        set => PropertyChange(ref tags, value, nameof(Tags));
    }
    public string Id
    {
        get => id;
        set => PropertyChange(ref id, value, nameof(Id));
    }
    public bool IsCorrectVersion
    {
        get => isCorrectVersion;
        set => PropertyChange(ref isCorrectVersion, value, nameof(Id));
    }
    public ICommand? ReadModCommand { get; set; } = null;
    public ICommand? DeleteModCommand { get; set; } = null;
}
