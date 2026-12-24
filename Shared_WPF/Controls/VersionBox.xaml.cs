using Model;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Shared_WPF.Controls
{
    /// <summary>
    /// Логика взаимодействия для VersionBox.xaml
    /// </summary>
    public partial class VersionBox : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void PropertyChange(string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public static readonly DependencyProperty VersionProperty =
            DependencyProperty.Register(
                "Version",
                typeof(EntityVersion),
                typeof(VersionBox),
                new FrameworkPropertyMetadata(
                    new EntityVersion(),
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnVersionChanged
                )
            );
        private static void OnVersionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Я видел такие баги, которые и не снились моему отцу.
            var box = (VersionBox)d;
            var oldV = (EntityVersion)e.OldValue;
            var newV = (EntityVersion)e.NewValue;
            if (oldV.A != newV.A) box.PropertyChange("ValueA");
            if (oldV.B != newV.B) box.PropertyChange("ValueB");
            if (oldV.C != newV.C) box.PropertyChange("ValueC");
            if (oldV.Type != newV.Type) box.PropertyChange("ValueType");
        }

        /// <summary>
        /// Value, Result, etc.
        /// </summary>
        public EntityVersion Version
        {
            get => (EntityVersion)GetValue(VersionProperty);
            set => SetValue(VersionProperty, value);
        }
        public int ValueA
        {
            get => Version.A;
            set
            {
                if (Version.A == value) return;
                Version = new(Version.Type, value, Version.B, Version.C);
            }
        }
        public int ValueB
        {
            get => Version.B;
            set
            {
                if (Version.B == value) return;
                Version = new(Version.Type, Version.A, value, Version.C);
            }
        }
        public int ValueC
        {
            get => Version.C;
            set
            {
                if (Version.C == value) return;
                Version = new(Version.Type, Version.A, Version.B, value);
            }
        }
        public int ValueType
        {
            get => (int)Version.Type;
            set
            {
                if (value < 0 || value > 2 || Version.Type == (TypeVersion)value) return;
                Version = new((TypeVersion)value, Version.A, Version.B, Version.C);
            }
        }

        public VersionBox()
        {
            InitializeComponent();
            MainGrid.DataContext = this;
        }
    }
}
