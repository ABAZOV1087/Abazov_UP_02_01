using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using IOPath = System.IO.Path;

namespace AbazovBicycleDriveApp
{
    /// <summary>
    /// Страница отображения каталога товаров с разграничением прав доступа по ролям.
    /// </summary>
    public partial class ProductsPage : Page
    {
        private static bool _isEditWindowOpen;

        public ProductsPage()
        {
            InitializeComponent();
            ConfigureAccessByRole();
        }

        /// <summary>
        /// Настраивает доступность элементов управления в зависимости от роли авторизованного пользователя.
        /// </summary>
        private void ConfigureAccessByRole()
        {
            string roleName = Core.CurrentUser?.Role?.Name ?? "Гость";

            bool isManagerOrAdmin = roleName == "Менеджер" || roleName == "Администратор";
            bool isAdmin = roleName == "Администратор";

            FilterPanel.Visibility = isManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = isManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;
            AddProductButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            DeleteProductButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshProducts();
        }

        /// <summary>
        /// Загружает товары из БД и применяет текущие параметры поиска, фильтрации и сортировки.
        /// </summary>
        public void RefreshProducts()
        {
            try
            {
                IEnumerable<Product> query = Core.Context.Product
                    .Include(p => p.Category)
                    .Include(p => p.Manufacturer)
                    .Include(p => p.Supplier)
                    .ToList();

                if (FilterPanel.Visibility == Visibility.Visible)
                {
                    string search = SearchTextBox.Text?.Trim().ToLower() ?? string.Empty;
                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(p =>
                            (p.Article != null && p.Article.ToLower().Contains(search)) ||
                            (p.Name != null && p.Name.ToLower().Contains(search)) ||
                            (p.Description != null && p.Description.ToLower().Contains(search)) ||
                            (p.Unit != null && p.Unit.ToLower().Contains(search)) ||
                            (p.Category?.Name != null && p.Category.Name.ToLower().Contains(search)) ||
                            (p.Manufacturer?.Name != null && p.Manufacturer.Name.ToLower().Contains(search)) ||
                            (p.Supplier?.Name != null && p.Supplier.Name.ToLower().Contains(search)));
                    }

                    switch (DiscountFilterComboBox.SelectedIndex)
                    {
                        case 1:
                            query = query.Where(p => p.Discount >= 0 && p.Discount <= 11);
                            break;
                        case 2:
                            query = query.Where(p => p.Discount >= 12 && p.Discount <= 18);
                            break;
                        case 3:
                            query = query.Where(p => p.Discount >= 19);
                            break;
                    }

                    switch (SortComboBox.SelectedIndex)
                    {
                        case 1:
                            query = query.OrderBy(p => p.StockQuantity);
                            break;
                        case 2:
                            query = query.OrderByDescending(p => p.StockQuantity);
                            break;
                        case 3:
                            query = query.OrderBy(p => p.FinalPrice);
                            break;
                        case 4:
                            query = query.OrderByDescending(p => p.FinalPrice);
                            break;
                        case 5:
                            query = query.OrderBy(p => p.Discount);
                            break;
                        case 6:
                            query = query.OrderByDescending(p => p.Discount);
                            break;
                    }
                }

                ProductsListBox.ItemsSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка товаров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            if (IsLoaded)
            {
                RefreshProducts();
            }
        }

        /// <summary>
        /// Открывает окно добавления нового товара для администратора.
        /// </summary>
        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            OpenProductWindow(null);
        }

        /// <summary>
        /// Открывает окно редактирования выбранного товара по двойному клику (только для администратора).
        /// </summary>
        private void ProductsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Core.CurrentUser?.Role?.Name != "Администратор")
            {
                return;
            }

            if (ProductsListBox.SelectedItem is Product selectedProduct)
            {
                OpenProductWindow(selectedProduct);
            }
        }

        /// <summary>
        /// Открывает окно добавления/редактирования товара с запретом открытия нескольких окон одновременно.
        /// </summary>
        private void OpenProductWindow(Product product)
        {
            if (_isEditWindowOpen)
            {
                MessageBox.Show(
                    "Окно редактирования товара уже открыто.\nЗакройте текущее окно перед открытием нового.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            _isEditWindowOpen = true;
            ProductEditWindow window = new ProductEditWindow(product);
            window.Closed += (s, args) =>
            {
                _isEditWindowOpen = false;
                RefreshProducts();
            };
            window.Show();
        }

        /// <summary>
        /// Удаляет выбранный товар после проверки отсутствия его в заказах.
        /// </summary>
        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(ProductsListBox.SelectedItem is Product selectedProduct))
            {
                MessageBox.Show(
                    "Выберите товар в списке для удаления.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            bool isInOrder = Core.Context.OrderProduct.Any(op => op.ProductId == selectedProduct.Id);
            if (isInOrder)
            {
                MessageBox.Show(
                    "Удаление невозможно: выбранный товар присутствует в одном или нескольких заказах.",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                $"Вы действительно хотите безвозвратно удалить товар «{selectedProduct.Name}»?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                string oldImage = selectedProduct.ImagePath;
                Core.Context.Product.Remove(selectedProduct);
                Core.Context.SaveChanges();

                if (!string.IsNullOrWhiteSpace(oldImage))
                {
                    string filePath = IOPath.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", oldImage);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                RefreshProducts();
                MessageBox.Show("Товар успешно удалён.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить товар: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new OrdersPage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }
    }
}

