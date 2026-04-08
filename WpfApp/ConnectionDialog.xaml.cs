using System.Windows;
using System.Windows.Media;

namespace NefteAvtomatika
{
    public partial class ConnectionDialog : Window
    {
        public ConnectionDialog()
        {
            InitializeComponent();
            tbConnStr.Text = DatabaseHelper.GetConnectionString();
        }

        private void BtnTest_Click(object sender, RoutedEventArgs e)
        {
            DatabaseHelper.SetConnectionString(tbConnStr.Text.Trim());
            bool ok = DatabaseHelper.TestConnection();

            borderStatus.Visibility = Visibility.Visible;
            if (ok)
            {
                borderStatus.Background = new SolidColorBrush(Color.FromRgb(200, 230, 201));
                tbTestResult.Foreground = new SolidColorBrush(Color.FromRgb(27, 94, 32));
                tbTestResult.Text = "✔ Подключение успешно!";
            }
            else
            {
                borderStatus.Background = new SolidColorBrush(Color.FromRgb(255, 205, 210));
                tbTestResult.Foreground = new SolidColorBrush(Color.FromRgb(183, 28, 28));
                tbTestResult.Text = "✘ Не удалось подключиться. Проверьте строку подключения.";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            DatabaseHelper.SetConnectionString(tbConnStr.Text.Trim());
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
