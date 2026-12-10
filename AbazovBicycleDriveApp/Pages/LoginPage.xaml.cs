using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AbazovBicycleDriveApp
{
    /// <summary>
    /// Страница авторизации пользователей и входа в гостевом режиме.
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Проверяет введённые логин и пароль по базе данных и открывает каталог товаров.
        /// </summary>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Поля «Логин» и «Пароль» обязательны для заполнения.\nВведите учётные данные и повторите попытку.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                User user = Core.Context.User
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user == null)
                {
                    MessageBox.Show(
                        "Неверный логин или пароль.\nПроверьте правильность ввода раскладки клавиатуры и регистра символов.",
                        "Ошибка авторизации",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                Core.CurrentUser = user;
                NavigationService?.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка подключения к базе данных: {ex.Message}",
                    "Ошибка системы",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Выполняет переход к просмотру товаров в роли гостя без авторизации.
        /// </summary>
        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService?.Navigate(new ProductsPage());
        }
    }
}
