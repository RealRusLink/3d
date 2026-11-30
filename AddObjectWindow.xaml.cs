using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace helloapp
{
    public partial class AddObjectWindow : Window
    {
        public MeshObject? CreatedObject { get; private set; }

        public AddObjectWindow(double defaultX = 0, double defaultY = 0, double defaultZ = 80)
        {
            InitializeComponent();
            PosXBox.Text = defaultX.ToString("0.##", CultureInfo.InvariantCulture);
            PosYBox.Text = defaultY.ToString("0.##", CultureInfo.InvariantCulture);
            PosZBox.Text = defaultZ.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static bool TryParseDouble(string text, out double value)
        {
            return double.TryParse(
                text.Trim().Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

        private void OnAddClick(object sender, RoutedEventArgs e)
        {
            if (!TryParseDouble(PosXBox.Text, out double x) ||
                !TryParseDouble(PosYBox.Text, out double y) ||
                !TryParseDouble(PosZBox.Text, out double z) ||
                !TryParseDouble(ScaleBox.Text, out double scale) ||
                !TryParseDouble(RotXBox.Text, out double rxDeg) ||
                !TryParseDouble(RotYBox.Text, out double ryDeg) ||
                !TryParseDouble(RotZBox.Text, out double rzDeg))
            {
                MessageBox.Show(this, "Please enter valid numeric values.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (scale <= 0)
            {
                MessageBox.Show(this, "Scale must be greater than zero.", "Invalid Scale", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var anchor = new Anchor(
                new Point(x, y, z),
                rxDeg * Math.PI / 180.0,
                ryDeg * Math.PI / 180.0,
                rzDeg * Math.PI / 180.0);

            string? shapeName = (ShapeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            CreatedObject = shapeName == "Pyramid"
                ? new Pyramid(anchor, scale)
                : new Cube(anchor, scale);

            DialogResult = true;
        }
    }
}
