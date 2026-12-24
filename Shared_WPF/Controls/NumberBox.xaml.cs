using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Printing.IndexedProperties;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Shared_WPF.Controls
{
    /// <summary>
    /// Логика взаимодействия для NumberBox.xaml
    /// </summary>
    public partial class NumberBox : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void PropertyChange(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                "Value",
                typeof(int),
                typeof(NumberBox),
                new FrameworkPropertyMetadata(
                    0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnValueChanged,
                    CorrectValue
                )
            );

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var box = (NumberBox)d;
            box.PropertyChange(nameof(Value));
        }

        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register(
                "MinValue",
                typeof(int),
                typeof(NumberBox),
                new FrameworkPropertyMetadata(int.MinValue)
            );

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(
                "MaxValue",
                typeof(int),
                typeof(NumberBox),
                new FrameworkPropertyMetadata(int.MaxValue)
            );

        private static object CorrectValue(DependencyObject d, object baseValue)
        {
            // Я видел такие баги, которые и не снились моему отцу.
            NumberBox num = (NumberBox)d;
            int currentValue = (int)baseValue;
            if (currentValue > num.MaxValue) return num.MaxValue;
            if (currentValue < num.MinValue) return num.MinValue;
            return currentValue;
        }

        /// <summary>
        /// Value, Result, etc.
        /// </summary>
        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
        public int MinValue
        {
            get => (int)GetValue(MinValueProperty);
            set => SetValue(MinValueProperty, value);
        }
        public int MaxValue
        {
            get => (int)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public NumberBox()
        {
            InitializeComponent();
            MainGrid.DataContext = this;
        }

        private void Input_LostFocus(object sender, RoutedEventArgs e)
        {
            if (Input.Text == Value.ToString()) return;
            if (int.TryParse(Input.Text, out int v))
            {
                v = Math.Clamp(v, MinValue, MaxValue);
                Value = v;
                Input.Text = v.ToString();
            }
            else
            {
                Input.Text = Value.ToString();
            }
        }
    }
}
