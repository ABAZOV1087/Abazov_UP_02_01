using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AbazovBicycleDriveApp
{
    /// <summary>
    /// Страница просмотра и управления заказами для менеджера и администратора.
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            bool isAdmin = Core.CurrentUser?.Role?.Name == "Администратор";
            AddOrderButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            DeleteOrderButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshOrders();
        }

        /// <summary>
        /// Загружает актуальный список заказов из базы данных.
        /// </summary>
        public void RefreshOrders()
        {
            try
            {
                OrdersListBox.ItemsSource = Core.Context.Order
                    .Include(o => o.OrderStatus)
                    .Include(o => o.PickupPoint)
                    .Include(o => o.User)
                    .Include(o => o.OrderProduct.Select(op => op.Product))
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderEditWindow window = new OrderEditWindow(null);
            if (window.ShowDialog() == true)
            {
                RefreshOrders();
            }
        }

        private void OrdersListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Core.CurrentUser?.Role?.Name != "Администратор")
            {
                return;
            }

            if (OrdersListBox.SelectedItem is Order selectedOrder)
            {
                OrderEditWindow window = new OrderEditWindow(selectedOrder);
                if (window.ShowDialog() == true)
                {
                    RefreshOrders();
                }
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(OrdersListBox.SelectedItem is Order selectedOrder))
            {
                MessageBox.Show("Выберите заказ для удаления.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                $"Удалить заказ №{selectedOrder.Id}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                Core.Context.OrderProduct.RemoveRange(selectedOrder.OrderProduct);
                Core.Context.Order.Remove(selectedOrder);
                Core.Context.SaveChanges();
                RefreshOrders();
                MessageBox.Show("Заказ успешно удалён.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
