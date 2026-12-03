using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP2
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordInput.Password;

            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show(
                    "Введите логин и пароль. Оба поля обязательны для заполнения.",
                    "Вход в систему",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new VeloDriveDBEntities())
                {
                    Users user = context.Users.FirstOrDefault(u => u.UserLogin == login);

                    // Пароль сравниваем в коде: SQL Server сравнивает строки без учёта регистра
                    if (user == null || user.UserPassword != password)
                    {
                        MessageBox.Show(
                            "Неверный логин или пароль. Проверьте введённые данные и попробуйте снова.",
                            "Ошибка входа",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        PasswordInput.Clear();
                        return;
                    }

                    // Роль читаем внутри using, пока контекст не закрыт
                    Session.SignIn(user.FullName, user.UserRoles.RoleName);
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных. Проверьте, что SQL Server запущен, и повторите попытку.",
                    "Ошибка подключения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            NavigationService.Navigate(new ProductsPage());
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignInAsGuest();
            NavigationService.Navigate(new ProductsPage());
        }
    }
}