using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Shared_WPF;

public class RelayCommand : ICommand
{
    private Action<object> execute;
    private Func<object, bool> canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }

    public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null!)
    {
        this.execute = execute;
        this.canExecute = canExecute;
    }

    /// <summary>
    /// Can execute Command?
    /// </summary>
    /// <param name="parameter">parameter for CanExecute</param>
    public bool CanExecute(object? parameter)
    {
        return this.canExecute == null || this.canExecute(parameter);
    }

    /// <summary>
    /// Execute Command
    /// </summary>
    /// <param name="parameter">parameter for Command</param>
    public void Execute(object? parameter)
    {
        this.execute(parameter);
    }
}
