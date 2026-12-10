using System.Windows;
using System.Windows.Navigation;

namespace AbazovBuildingMaterialsApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }

        public void UpdateUserHeader()
        {
            if (Core.CurrentUser == null)
            {
                UserFioText.Text = "Гость";
                LogoutBtn.Visibility = Visibility.Visible;
            }
            else
            {
                UserFioText.Text = $"{Core.CurrentUser.LastName} {Core.CurrentUser.FirstName} {Core.CurrentUser.MiddleName} ({Core.CurrentUser.Role.RoleName})";
                LogoutBtn.Visibility = Visibility.Visible;
            }
        }

        public void ClearUserHeader()
        {
            UserFioText.Text = string.Empty;
            LogoutBtn.Visibility = Visibility.Collapsed;
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            ClearUserHeader();
            MainFrame.Navigate(new LoginPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is System.Windows.Controls.Page page && !string.IsNullOrWhiteSpace(page.Title))
            {
                this.Title = $"ООО «СтройМаркет» — {page.Title}";
            }
        }
    }
}
