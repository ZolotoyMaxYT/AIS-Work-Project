using Shared_WPF.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Shared_WPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для TextEditor.xaml
    /// </summary>
    public partial class TextEditor : Window
    {
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(
                "Text",
                typeof(string),
                typeof(TextEditor),
                new UIPropertyMetadata("Empty text")
            );
        public static readonly DependencyProperty TextTitleProperty =
            DependencyProperty.Register(
                "TextTitle",
                typeof(string),
                typeof(TextEditor),
                new UIPropertyMetadata("TEXT EDITOR")
            );

        /// <summary>
        /// Current text of Editor (Use <see cref="Result"/> for get result of Editor)
        /// </summary>
        public string Text 
        {
            get => (string)GetValue(TextProperty); 
            set => SetValue(TextProperty, value);
        }
        /// <summary>
        /// Title of Editor
        /// </summary>
        public string TextTitle
        {
            get => (string)GetValue(TextTitleProperty);
            set => SetValue(TextTitleProperty, value);
        }


        public ICommand DoneCommand { get; private set; }
        public ICommand BackCommand { get; private set; }

        /// <summary>
        /// Result of Editor
        /// </summary>
        public string Result { get; private set; }

        public TextEditor(string title, string value)
        {
            InitializeComponent();
            DoneCommand = new RelayCommand(Done);
            BackCommand = new RelayCommand(Back);
            TextTitle = title;
            Result = value;
            Text = value;
            this.DataContext = this; // ну типа. на всякий случай. ага
        }

        private void Done(object parameter)
        {
            Result = Text;
            this.Close();
        }
        private void Back(object parameter)
        {
            this.Close();
        }
    }
}
