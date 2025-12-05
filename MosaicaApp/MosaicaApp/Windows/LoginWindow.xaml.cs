using System.Windows;

namespace MosaicaApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string pass = PxbPassword.Password.Trim();

            // ИМИТАЦИЯ БАЗЫ ПОЛЬЗОВАТЕЛЕЙ
            if (login == "admin" && pass == "admin")
            {
                App.CurrentUserRole = 1; // Полные права
                App.CurrentUserName = "Администратор";
                OpenMainWindow();
            }
            else if (login == "master" && pass == "master")
            {
                App.CurrentUserRole = 2; // Мастер
                App.CurrentUserName = "Мастер производства";
                OpenMainWindow();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUserRole = 0; // Гость
            App.CurrentUserName = "Гость";
            OpenMainWindow();
        }

        private void OpenMainWindow()
        {
            // Открываем главное окно и закрываем окно логина
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}