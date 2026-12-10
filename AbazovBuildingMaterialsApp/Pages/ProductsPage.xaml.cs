using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AbazovBuildingMaterialsApp
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            ConfigureAccess();
            LoadManufacturers();
            RefreshProducts();
        }

        private void ConfigureAccess()
        {
            string role = Core.CurrentUser?.Role?.RoleName ?? "Гость";
            if (role == "Менеджер" || role == "Администратор")
            {
                FilterPanel.Visibility = Visibility.Visible;
                OrdersBtn.Visibility = Visibility.Visible;
            }
            else
            {
                FilterPanel.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Collapsed;
            }

            if (role == "Администратор")
            {
                AddProductBtn.Visibility = Visibility.Visible;
                DeleteProductBtn.Visibility = Visibility.Visible;
            }
            else
            {
                AddProductBtn.Visibility = Visibility.Collapsed;
                DeleteProductBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadManufacturers()
        {
            var items = new List<string> { "Все производители" };
            items.AddRange(Core.Context.Manufacturer.Select(m => m.ManufacturerName).ToList());
            ManufacturerFilterBox.ItemsSource = items;
            ManufacturerFilterBox.SelectedIndex = 0;
        }

        public void RefreshProducts()
        {
            IEnumerable<Product> query = Core.Context.Product.ToList();

            if (FilterPanel.Visibility == Visibility.Visible)
            {
                string search = SearchBox.Text?.Trim().ToLower() ?? "";
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(p =>
                        (p.Article != null && p.Article.ToLower().Contains(search)) ||
                        (p.ProductName != null && p.ProductName.ToLower().Contains(search)) ||
                        (p.Description != null && p.Description.ToLower().Contains(search)) ||
                        (p.Category?.CategoryName != null && p.Category.CategoryName.ToLower().Contains(search)) ||
                        (p.Manufacturer?.ManufacturerName != null && p.Manufacturer.ManufacturerName.ToLower().Contains(search)) ||
                        (p.Supplier?.SupplierName != null && p.Supplier.SupplierName.ToLower().Contains(search))
                    );
                }

                if (ManufacturerFilterBox.SelectedItem is string selectedManufacturer && selectedManufacturer != "Все производители")
                {
                    query = query.Where(p => p.Manufacturer != null && p.Manufacturer.ManufacturerName == selectedManufacturer);
                }

                switch (SortBox.SelectedIndex)
                {
                    case 1:
                        query = query.OrderBy(p => p.FinalPrice);
                        break;
                    case 2:
                        query = query.OrderByDescending(p => p.FinalPrice);
                        break;
                    case 3:
                        query = query.OrderBy(p => p.StockQuantity);
                        break;
                    case 4:
                        query = query.OrderByDescending(p => p.StockQuantity);
                        break;
                    case 5:
                        query = query.OrderBy(p => p.Discount);
                        break;
                    case 6:
                        query = query.OrderByDescending(p => p.Discount);
                        break;
                }
            }

            ProductsListView.ItemsSource = query.ToList();
        }

        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
                RefreshProducts();
        }

        private void ProductsListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Core.CurrentUser?.Role?.RoleName != "Администратор")
                return;

            if (ProductsListView.SelectedItem is Product selectedProduct)
            {
                OpenEditWindow(selectedProduct);
            }
        }

        private void AddProductBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow(null);
        }

        private void OpenEditWindow(Product product)
        {
            if (Core.IsEditWindowOpen)
            {
                MessageBox.Show("Окно редактирования товара уже открыто. Закройте текущее окно перед открытием нового.", "Ограничение", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            ProductEditWindow win = new ProductEditWindow(product);
            win.Closed += (s, args) => RefreshProducts();
            win.Show();
        }

        private void DeleteProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!(ProductsListView.SelectedItem is Product selectedProduct))
            {
                MessageBox.Show("Выберите товар из списка для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isInOrder = Core.Context.OrderProduct.Any(op => op.ProductID == selectedProduct.ProductID);
            if (isInOrder)
            {
                MessageBox.Show("Удаление невозможно: выбранный товар присутствует в одном или нескольких заказах.", "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var confirm = MessageBox.Show($"Вы действительно хотите безвозвратно удалить товар «{selectedProduct.ProductName}»?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.Yes)
            {
                Core.Context.Product.Remove(selectedProduct);
                Core.Context.SaveChanges();
                RefreshProducts();
            }
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage());
        }
    }
}
