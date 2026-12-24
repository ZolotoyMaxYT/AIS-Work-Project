using BussinesLogic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Shared_WPF;

/// <summary>
/// Base ViewModel for WPF
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    /// <summary>
    /// Logic (Core) of MVVM
    /// </summary>
    protected ModWPFModel Model;

    /// <summary>
    /// Close Window (View)
    /// </summary>
    public Action Close;

    /// <summary>
    /// Open MessageBox : Info
    /// </summary>
    /// <param name="message">message for MessageBox</param>
    public void SendMessage(string message)
    {
        MessageBox.Show(message, "Info", MessageBoxButton.OK);
    }

    /// <summary>
    /// Open MessageBox : Warning!
    /// </summary>
    /// <param name="message">message for MessageBox</param>
    public void SendWarning(string message)
    {
        MessageBox.Show(message, "Warning!", MessageBoxButton.OK);
    }

    /// <summary>
    /// PropertyChanged Event
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Call every time, when Binding property is changed
    /// </summary>
    /// <param name="propertyName">Name of property</param>
    public void OnPropertyChanged(string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public BaseViewModel(ModWPFModel model)
    {
        Model = model;
    }
}
