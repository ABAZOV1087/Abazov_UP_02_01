using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace AbazovBicycleDriveApp
{
    /// <summary>
    /// Главное окно приложения, обеспечивающее навигацию между страницами и отображение данных пользователя.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }

        /// <summary>
        /// Обновляет заголовок окна, ФИО пользователя в правом верхнем углу и видимость кнопки «Назад» при переходе.
        /// </summary>
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is Page currentPage)
            {
                Title = $"ООО «ВелосипедДрайв» — {currentPage.Title}";
                PageHeaderTextBlock.Text = currentPage.Title;
            }

            if (e.Content is LoginPage)
            {
                Core.CurrentUser = null;
                UserFullNameTextBlock.Text = string.Empty;
                BackButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                UserFullNameTextBlock.Text = Core.CurrentUser != null
                    ? $"{Core.CurrentUser.FullName} ({Core.CurrentUser.Role.Name})"
                    : "Гость";
                BackButton.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Выполняет возврат на предыдущую страницу приложения.
        /// </summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }
    }
}
