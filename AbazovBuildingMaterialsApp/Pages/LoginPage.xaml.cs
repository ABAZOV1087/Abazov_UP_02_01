using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AbazovBuildingMaterialsApp
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль для входа в систему.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            User user = Core.Context.User.FirstOrDefault(u => u.Login == login && u.Password == password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль. Проверьте правильность введённых данных и повторите попытку.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Core.CurrentUser = user;
            ((MainWindow)Application.Current.MainWindow).UpdateUserHeader();
            NavigationService.Navigate(new ProductsPage());
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            ((MainWindow)Application.Current.MainWindow).UpdateUserHeader();
            NavigationService.Navigate(new ProductsPage());
        }
    }
}
