using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using IOPath = System.IO.Path;

namespace AbazovBicycleDriveApp
{
    /// <summary>
    /// Окно добавления нового и редактирования существующего товара.
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private readonly Product _currentProduct;
        private readonly bool _isNew;
        private string _selectedSourceImagePath;

        public ProductEditWindow(Product product)
        {
            InitializeComponent();

            CategoryComboBox.ItemsSource = Core.Context.Category.ToList();
            ManufacturerComboBox.ItemsSource = Core.Context.Manufacturer.ToList();
            SupplierComboBox.ItemsSource = Core.Context.Supplier.ToList();

            if (product == null)
            {
                _isNew = true;
                _currentProduct = new Product();
                Title = "Добавление нового товара";
                IdPanel.Visibility = Visibility.Collapsed;
                UnitTextBox.Text = "шт.";
                DiscountTextBox.Text = "0";
                LoadStubImage();
            }
            else
            {
                _isNew = false;
                _currentProduct = product;
                Title = "Редактирование товара";
                IdPanel.Visibility = Visibility.Visible;
                LoadProductData();
            }
        }

        private void LoadStubImage()
        {
            string stubPath = IOPath.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "picture.png");
            if (System.IO.File.Exists(stubPath))
            {
                PreviewImage.Source = new BitmapImage(new Uri(stubPath, UriKind.Absolute));
            }
        }

        /// <summary>
        /// Загружает актуальные данные выбранного товара из БД в поля формы.
        /// </summary>
        private void LoadProductData()
        {
            IdTextBox.Text = _currentProduct.Id.ToString();
            ArticleTextBox.Text = _currentProduct.Article;
            NameTextBox.Text = _currentProduct.Name;
            CategoryComboBox.SelectedValue = _currentProduct.CategoryId;
            ManufacturerComboBox.SelectedValue = _currentProduct.ManufacturerId;
            SupplierComboBox.SelectedValue = _currentProduct.SupplierId;
            PriceTextBox.Text = _currentProduct.Price.ToString("F2", CultureInfo.InvariantCulture);
            UnitTextBox.Text = _currentProduct.Unit;
            StockTextBox.Text = _currentProduct.StockQuantity.ToString();
            DiscountTextBox.Text = _currentProduct.Discount.ToString();
            DescriptionTextBox.Text = _currentProduct.Description;
            PreviewImage.Source = _currentProduct.DisplayImage;
        }

        private void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedSourceImagePath = dialog.FileName;
                BitmapImage preview = new BitmapImage();
                preview.BeginInit();
                preview.CacheOption = BitmapCacheOption.OnLoad;
                preview.UriSource = new Uri(_selectedSourceImagePath, UriKind.Absolute);
                preview.EndInit();
                PreviewImage.Source = preview;
            }
        }

        /// <summary>
        /// Изменяет размер изображения до 300x200 пикселей и сохраняет его в папку Images приложения.
        /// </summary>
        private string SaveResizedImage(string sourcePath)
        {
            string imagesFolder = IOPath.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            System.IO.Directory.CreateDirectory(imagesFolder);

            string fileName = $"{Guid.NewGuid():N}.jpg";
            string destPath = IOPath.Combine(imagesFolder, fileName);

            using (System.Drawing.Image srcImage = System.Drawing.Image.FromFile(sourcePath))
            using (Bitmap resized = new Bitmap(300, 200))
            using (Graphics graphics = Graphics.FromImage(resized))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(srcImage, 0, 0, 300, 200);
                resized.Save(destPath, ImageFormat.Jpeg);
            }

            return fileName;
        }

        /// <summary>
        /// Проверяет введённые значения и сохраняет товар в базе данных.
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text) ||
                string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                string.IsNullOrWhiteSpace(UnitTextBox.Text) ||
                CategoryComboBox.SelectedValue == null ||
                ManufacturerComboBox.SelectedValue == null ||
                SupplierComboBox.SelectedValue == null)
            {
                MessageBox.Show(
                    "Заполните все обязательные текстовые поля и выберите значения из выпадающих списков.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string normalizedPrice = PriceTextBox.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(normalizedPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show(
                    "Стоимость товара должна быть неотрицательным числом (допускаются сотые части, например 12500.50).",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(StockTextBox.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show(
                    "Количество на складе должно быть целым неотрицательным числом.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(DiscountTextBox.Text.Trim(), out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show(
                    "Действующая скидка должна быть целым числом от 0 до 100.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                _currentProduct.Article = ArticleTextBox.Text.Trim();
                _currentProduct.Name = NameTextBox.Text.Trim();
                _currentProduct.CategoryId = (int)CategoryComboBox.SelectedValue;
                _currentProduct.ManufacturerId = (int)ManufacturerComboBox.SelectedValue;
                _currentProduct.SupplierId = (int)SupplierComboBox.SelectedValue;
                _currentProduct.Price = Math.Round(price, 2);
                _currentProduct.Unit = UnitTextBox.Text.Trim();
                _currentProduct.StockQuantity = stock;
                _currentProduct.Discount = discount;
                _currentProduct.Description = DescriptionTextBox.Text?.Trim();

                if (!string.IsNullOrEmpty(_selectedSourceImagePath))
                {
                    string oldFileName = _currentProduct.ImagePath;
                    _currentProduct.ImagePath = SaveResizedImage(_selectedSourceImagePath);

                    if (!_isNew && !string.IsNullOrWhiteSpace(oldFileName))
                    {
                        string oldFullPath = IOPath.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", oldFileName);
                        if (System.IO.File.Exists(oldFullPath))
                        {
                            System.IO.File.Delete(oldFullPath);
                        }
                    }
                }

                if (_isNew)
                {
                    Core.Context.Product.Add(_currentProduct);
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Данные товара успешно сохранены.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
