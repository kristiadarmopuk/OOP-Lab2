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

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            s.Text = string.Empty;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            double xVal, yVal, zVal;

            if (!double.TryParse(x.Text, out xVal))
            {
                MessageBox.Show("Некоректне значення x!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(y.Text, out yVal))
            {
                MessageBox.Show("Некоректне значення y!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(z.Text, out zVal))
            {
                MessageBox.Show("Некоректне значення z!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                double result = (2 * Math.Cos(Math.Pow(xVal, 2)) - 1 / Math.Sqrt(2) + Math.Pow(Math.E, 2)) / (2.0 / 3.0 + Math.Sin(Math.Pow(yVal, (2 - zVal))));
                result = Math.Round(result, 3);
                s.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при обчисленні: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}