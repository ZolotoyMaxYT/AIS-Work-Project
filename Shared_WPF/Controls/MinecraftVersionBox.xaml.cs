using Model;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Shared_WPF.Controls
{
    /// <summary>
    /// Логика взаимодействия для MinecraftVersionBox.xaml
    /// </summary>
    public partial class MinecraftVersionBox : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void PropertyChange(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                "Value",
                typeof(ModMinecraftVersion),
                typeof(MinecraftVersionBox),
                new FrameworkPropertyMetadata(
                    new ModMinecraftVersion(),
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnValueChanged));

        /// <summary>
        /// Value, Result, etc.
        /// </summary>
        public ModMinecraftVersion Value
        {
            get => (ModMinecraftVersion)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
        private bool _isSyncing;

        public EntityVersion ValueFirst
        {
            get => Value.First;
            set
            {
                if (_isSyncing || Value.First == value) return;
                _isSyncing = true;
                try
                {
                    Value = new ModMinecraftVersion(value, Value.Last);
                }
                finally { _isSyncing = false; }
                PropertyChange(nameof(ValueFirst));
            }
        }

        public EntityVersion ValueLast
        {
            get => Value.Last;
            set
            {
                if (_isSyncing || Value.Last == value) return;
                _isSyncing = true;
                try
                {
                    Value = new ModMinecraftVersion(Value.First, value);
                }
                finally { _isSyncing = false; }
                PropertyChange(nameof(ValueLast));
            }
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Я видел такие баги, которые и не снились моему отцу.
            var box = (MinecraftVersionBox)d;
            if (box._isSyncing) return;
            box.PropertyChange(nameof(ValueFirst));
            box.PropertyChange(nameof(ValueLast));
        }

        public MinecraftVersionBox()
        {
            InitializeComponent();
            MainGrid.DataContext = this;
        }
    }
}