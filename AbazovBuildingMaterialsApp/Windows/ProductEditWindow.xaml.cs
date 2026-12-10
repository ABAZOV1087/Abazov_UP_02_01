using Microsoft.Win32;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace AbazovBuildingMaterialsApp
{
    public partial class ProductEditWindow : Window
    {
        private Product _currentProduct;
        private string _selectedNewImageFile;

        public ProductEditWindow(Product product)
        {
            InitializeComponent();
            Core.IsEditWindowOpen = true;
            this.Closed += (s, e) => Core.IsEditWindowOpen = false;

            _currentProduct = product;
            LoadLists();

            if (_currentProduct == null)
            {
                this.Title = "Добавление товара";
                IdPanel.Visibility = Visibility.Collapsed;
                LoadPreview(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "picture.png"));
            }
            else
            {
                this.Title = "Редактирование товара";
                IdPanel.Visibility = Visibility.Visible;
                IdBox.Text = _currentProduct.ProductID.ToString();
                ArticleBox.Text = _currentProduct.Article;
                NameBox.Text = _currentProduct.ProductName;
                CategoryBox.SelectedItem = _currentProduct.Category;
                ManufacturerBox.SelectedItem = _currentProduct.Manufacturer;
                SupplierBox.SelectedItem = _currentProduct.Supplier;
                UnitBox.SelectedItem = _currentProduct.Unit;
                PriceBox.Text = _currentProduct.Price.ToString("F2", CultureInfo.InvariantCulture);
                StockBox.Text = _currentProduct.StockQuantity.ToString();
                DiscountBox.Text = _currentProduct.Discount.ToString();
                DescBox.Text = _currentProduct.Description;
                LoadPreview(_currentProduct.ImagePath);
            }
        }

        private void LoadLists()
        {
            CategoryBox.ItemsSource = Core.Context.Category.ToList();
            ManufacturerBox.ItemsSource = Core.Context.Manufacturer.ToList();
            SupplierBox.ItemsSource = Core.Context.Supplier.ToList();
            UnitBox.ItemsSource = Core.Context.Unit.ToList();
        }

        private void LoadPreview(string path)
        {
            if (!File.Exists(path)) return;
            BitmapImage bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(path, UriKind.Absolute);
            bmp.EndInit();
            PreviewImage.Source = bmp;
        }

        private void SelectPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };
            if (dlg.ShowDialog() == true)
            {
                _selectedNewImageFile = dlg.FileName;
                LoadPreview(_selectedNewImageFile);
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleBox.Text) || string.IsNullOrWhiteSpace(NameBox.Text) ||
                CategoryBox.SelectedItem == null || ManufacturerBox.SelectedItem == null ||
                SupplierBox.SelectedItem == null || UnitBox.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля и выберите значения из списков.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PriceBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена товара должна быть неотрицательным числом (допускаются сотые доли).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Количество на складе не может быть отрицательным.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(DiscountBox.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isNew = _currentProduct == null;
            if (isNew)
            {
                _currentProduct = new Product();
                Core.Context.Product.Add(_currentProduct);
            }

            _currentProduct.Article = ArticleBox.Text.Trim();
            _currentProduct.ProductName = NameBox.Text.Trim();
            _currentProduct.Category = (Category)CategoryBox.SelectedItem;
            _currentProduct.Manufacturer = (Manufacturer)ManufacturerBox.SelectedItem;
            _currentProduct.Supplier = (Supplier)SupplierBox.SelectedItem;
            _currentProduct.Unit = (Unit)UnitBox.SelectedItem;
            _currentProduct.Price = Math.Round(price, 2);
            _currentProduct.StockQuantity = stock;
            _currentProduct.Discount = discount;
            _currentProduct.Description = DescBox.Text?.Trim();

            if (!string.IsNullOrEmpty(_selectedNewImageFile))
            {
                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                Directory.CreateDirectory(imagesDir);

                if (!string.IsNullOrEmpty(_currentProduct.Photo))
                {
                    string oldFile = Path.Combine(imagesDir, _currentProduct.Photo);
                    if (File.Exists(oldFile) && !_currentProduct.Photo.Equals("picture.png", StringComparison.OrdinalIgnoreCase))
                    {
                        try { File.Delete(oldFile); } catch { }
                    }
                }

                string newFileName = $"{Guid.NewGuid():N}.jpg";
                string destPath = Path.Combine(imagesDir, newFileName);

                using (var srcImg = System.Drawing.Image.FromFile(_selectedNewImageFile))
                using (var resized = new Bitmap(300, 200))
                using (var g = Graphics.FromImage(resized))
                {
                    g.DrawImage(srcImg, 0, 0, 300, 200);
                    resized.Save(destPath, ImageFormat.Jpeg);
                }

                _currentProduct.Photo = newFileName;
            }

            Core.Context.SaveChanges();
            MessageBox.Show("Данные товара успешно сохранены.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
