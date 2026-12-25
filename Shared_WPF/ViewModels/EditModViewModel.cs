using BussinesLogic;
using Model;
using Shared_WPF.Windows;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Shared_WPF.ViewModels;

public class EditModViewModel : BaseViewModel
{
    public ICommand DoneCommand { get; private set; }
    public ICommand OpenDesciptionEditorCommand { get; private set; }
    public ICommand OpenTagsEditorCommand { get; private set; }
    public EditableMinecraftModDTO Mod { get; set; }

    public EditModViewModel(ModWPFModel model, EditableMinecraftModDTO mod) : base(model)
    {
        Mod = mod;
        DoneCommand = new RelayCommand(Done);
        OpenDesciptionEditorCommand = new RelayCommand(OpenDesciptionEditor);
        OpenTagsEditorCommand = new RelayCommand(OpenTagsEditor);
    }

    private void Done(object parameter)
    {
        if (Mod is null) return;
        switch (Model.Database.Update(Mod.Id, Mod.Name, Mod.Description, Mod.Author, Mod.Version, Mod.Rank, Mod.Tags))
        {
            case IsNotExistResult.NotID:
                SendWarning($"[{Mod.Id}] is not ID");
                break;
            case IsNotExistResult.IsNotExist:
                SendWarning($"Mod [{Mod.Id}] is not exist");
                break;
            case IsNotExistResult.Successful:
                SendMessage($"Mod [{Mod.Id}] is updated!");
                Model.Database.Read(Mod.Id, out var data);
                Mod.Update(data);
                Close?.Invoke();
                break;
        }
    }
    private void OpenDesciptionEditor(object parameter)
    {
        var editor = new TextEditor("Description", Mod.Description);
        editor.ShowDialog();
        Mod.Description = editor.Result;
    }

    private void OpenTagsEditor(object parameter)
    {
        var editor = new TextEditor("Tags", string.Join(Environment.NewLine, Mod.Tags));
        editor.ShowDialog();
        Mod.Tags = editor.Result.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
