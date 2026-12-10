using System;
using System.Linq;
using System.Windows;

namespace AbazovBicycleDriveApp
{
    /// <summary>
    /// Окно добавления и редактирования заказа администратором.
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private readonly Order _currentOrder;
        private readonly bool _isNew;

        public OrderEditWindow(Order order)
        {
            InitializeComponent();

            ProductComboBox.ItemsSource = Core.Context.Product.ToList();
            StatusComboBox.ItemsSource = Core.Context.OrderStatus.ToList();
            PickupPointComboBox.ItemsSource = Core.Context.PickupPoint.ToList();
            ClientComboBox.ItemsSource = Core.Context.User.ToList();

            if (order == null)
            {
                _isNew = true;
                _currentOrder = new Order();
                Title = "Добавление нового заказа";
                OrderDatePicker.SelectedDate = DateTime.Today;
                DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(3);
            }
            else
            {
                _isNew = false;
                _currentOrder = order;
                Title = $"Редактирование заказа №{order.Id}";
                LoadOrderData();
            }
        }

        private void LoadOrderData()
        {
            StatusComboBox.SelectedValue = _currentOrder.StatusId;
            PickupPointComboBox.SelectedValue = _currentOrder.PickupPointId;
            ClientComboBox.SelectedValue = _currentOrder.ClientId;
            OrderDatePicker.SelectedDate = _currentOrder.OrderDate;
            DeliveryDatePicker.SelectedDate = _currentOrder.DeliveryDate;

            OrderProduct firstItem = _currentOrder.OrderProduct.FirstOrDefault();
            if (firstItem != null)
            {
                ProductComboBox.SelectedValue = firstItem.ProductId;
                QuantityTextBox.Text = firstItem.Quantity.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductComboBox.SelectedValue == null ||
                StatusComboBox.SelectedValue == null ||
                PickupPointComboBox.SelectedValue == null ||
                ClientComboBox.SelectedValue == null ||
                OrderDatePicker.SelectedDate == null ||
                DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля заказа.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество товара должно быть целым положительным числом.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DeliveryDatePicker.SelectedDate.Value < OrderDatePicker.SelectedDate.Value)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _currentOrder.StatusId = (int)StatusComboBox.SelectedValue;
                _currentOrder.PickupPointId = (int)PickupPointComboBox.SelectedValue;
                _currentOrder.ClientId = (int)ClientComboBox.SelectedValue;
                _currentOrder.OrderDate = OrderDatePicker.SelectedDate.Value;
                _currentOrder.DeliveryDate = DeliveryDatePicker.SelectedDate.Value;

                int selectedProductId = (int)ProductComboBox.SelectedValue;

                if (_isNew)
                {
                    int maxCode = Core.Context.Order.Any() ? Core.Context.Order.Max(o => o.PickupCode) : 900;
                    _currentOrder.PickupCode = maxCode + 1;
                    Core.Context.Order.Add(_currentOrder);
                    Core.Context.SaveChanges();

                    Core.Context.OrderProduct.Add(new OrderProduct
                    {
                        OrderId = _currentOrder.Id,
                        ProductId = selectedProductId,
                        Quantity = quantity
                    });
                }
                else
                {
                    OrderProduct existingItem = _currentOrder.OrderProduct.FirstOrDefault();
                    if (existingItem != null)
                    {
                        Core.Context.OrderProduct.Remove(existingItem);
                    }
                    Core.Context.OrderProduct.Add(new OrderProduct
                    {
                        OrderId = _currentOrder.Id,
                        ProductId = selectedProductId,
                        Quantity = quantity
                    });
                }

                Core.Context.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
