using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AbazovBuildingMaterialsApp
{
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            if (Core.CurrentUser?.Role?.RoleName == "Администратор")
            {
                AddOrderBtn.Visibility = Visibility.Visible;
                DeleteOrderBtn.Visibility = Visibility.Visible;
            }
            RefreshOrders();
        }

        public void RefreshOrders()
        {
            OrdersListView.ItemsSource = Core.Context.Order.ToList();
        }

        private void OrdersListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Core.CurrentUser?.Role?.RoleName != "Администратор") return;

            if (OrdersListView.SelectedItem is Order selectedOrder)
            {
                OrderEditWindow win = new OrderEditWindow(selectedOrder);
                win.Closed += (s, args) => RefreshOrders();
                win.ShowDialog();
            }
        }

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            OrderEditWindow win = new OrderEditWindow(null);
            win.Closed += (s, args) => RefreshOrders();
            win.ShowDialog();
        }

        private void DeleteOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!(OrdersListView.SelectedItem is Order selectedOrder))
            {
                MessageBox.Show("Выберите заказ для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить заказ № {selectedOrder.OrderID}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Core.Context.Order.Remove(selectedOrder);
                Core.Context.SaveChanges();
                RefreshOrders();
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
