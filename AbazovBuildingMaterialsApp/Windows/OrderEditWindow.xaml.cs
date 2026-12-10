using System;
using System.Linq;
using System.Windows;

namespace AbazovBuildingMaterialsApp
{
    public partial class OrderEditWindow : Window
    {
        private Order _currentOrder;

        public OrderEditWindow(Order order)
        {
            InitializeComponent();
            _currentOrder = order;

            ProductBox.ItemsSource = Core.Context.Product.ToList();
            StatusBox.ItemsSource = Core.Context.OrderStatus.ToList();
            PickupBox.ItemsSource = Core.Context.PickupPoint.ToList();

            if (_currentOrder == null)
            {
                this.Title = "Добавление заказа";
                OrderDatePicker.SelectedDate = DateTime.Today;
                DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(7);
            }
            else
            {
                this.Title = "Редактирование заказа";
                var firstItem = _currentOrder.OrderProduct.FirstOrDefault();
                if (firstItem != null)
                {
                    ProductBox.SelectedItem = firstItem.Product;
                    QtyBox.Text = firstItem.Quantity.ToString();
                }
                StatusBox.SelectedItem = _currentOrder.OrderStatus;
                PickupBox.SelectedItem = _currentOrder.PickupPoint;
                OrderDatePicker.SelectedDate = _currentOrder.OrderDate;
                DeliveryDatePicker.SelectedDate = _currentOrder.DeliveryDate;
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProductBox.SelectedItem == null || StatusBox.SelectedItem == null || PickupBox.SelectedItem == null ||
                OrderDatePicker.SelectedDate == null || DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля заказа.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QtyBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Количество должно быть целым положительным числом.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isNew = _currentOrder == null;
            if (isNew)
            {
                _currentOrder = new Order
                {
                    ReceiveCode = new Random().Next(911, 999)
                };
                Core.Context.Order.Add(_currentOrder);
            }

            _currentOrder.OrderStatus = (OrderStatus)StatusBox.SelectedItem;
            _currentOrder.PickupPoint = (PickupPoint)PickupBox.SelectedItem;
            _currentOrder.OrderDate = OrderDatePicker.SelectedDate.Value;
            _currentOrder.DeliveryDate = DeliveryDatePicker.SelectedDate.Value;

            Core.Context.SaveChanges();

            if (!isNew)
            {
                var oldItems = Core.Context.OrderProduct.Where(op => op.OrderID == _currentOrder.OrderID).ToList();
                Core.Context.OrderProduct.RemoveRange(oldItems);
            }

            Core.Context.OrderProduct.Add(new OrderProduct
            {
                OrderID = _currentOrder.OrderID,
                ProductID = ((Product)ProductBox.SelectedItem).ProductID,
                Quantity = qty
            });

            Core.Context.SaveChanges();
            MessageBox.Show("Заказ успешно сохранён.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
