using Model;
using Shared_WPF.Windows;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Shared_WPF.ViewModels;

public class CreateNewModViewModel : BaseViewModel
{
    public ICommand DoneCommand { get; private set; }
    public ICommand OpenDesciptionEditorCommand { get; private set; }
    public ICommand OpenTagsEditorCommand { get; private set; }
    public EditableMinecraftModDTO Mod { get; private set; }

    public CreateNewModViewModel(ModWPFModel model) : base(model)
    {
        Mod = new();
        DoneCommand = new RelayCommand(Done);
        OpenDesciptionEditorCommand = new RelayCommand(OpenDesciptionEditor);
        OpenTagsEditorCommand = new RelayCommand(OpenTagsEditor);
    }

    private void Done(object parameter)
    {
        Mod.Id = MinecraftMod.FormatID(Mod.Id, Mod.MinecraftVersion.First);
        switch (Model.Database.Create(Mod.Id, Mod.Name, Mod.Description, Mod.Author, Mod.Version, Mod.MinecraftVersion, Mod.IsJavaMod, Mod.Rank, Mod.Tags))
        {
            case BussinesLogic.IsExistResult.NotID:
                SendWarning($"[{Mod.Id}] is not ID");
                break;
            case BussinesLogic.IsExistResult.IsExist:
                SendWarning($"Mod [{Mod.Id}] is exist");
                break;
            case BussinesLogic.IsExistResult.Successful:
                SendMessage($"Mod [{Mod.Id}] is created!");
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
