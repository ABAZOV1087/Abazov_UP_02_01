using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using IOPath = System.IO.Path;

namespace AbazovBicycleDriveApp
{
    public partial class Product
    {
        public BitmapImage DisplayImage
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = string.IsNullOrWhiteSpace(ImagePath)
                    ? IOPath.Combine(baseDir, "Resources", "picture.png")
                    : IOPath.Combine(baseDir, "Images", ImagePath);

                if (!System.IO.File.Exists(fullPath))
                {
                    fullPath = IOPath.Combine(baseDir, "Resources", "picture.png");
                }

                if (!System.IO.File.Exists(fullPath))
                {
                    return null;
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                bitmap.EndInit();
                return bitmap;
            }
        }

        public bool HasDiscount => Discount > 0;

        public decimal FinalPrice => HasDiscount
            ? Math.Round(Price * (100 - Discount) / 100m, 2)
            : Price;

        public Visibility OldPriceVisibility => HasDiscount ? Visibility.Visible : Visibility.Collapsed;

        public string OldPriceText => HasDiscount ? $"{Price:N2} руб." : string.Empty;

        public string FinalPriceText => $"{FinalPrice:N2} руб.";

        public Brush CardBackground
        {
            get
            {
                if (StockQuantity == 0)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D3D3D3"));
                }
                if (Discount > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#483D8B"));
                }
                return Brushes.White;
            }
        }

        public Brush CardForeground => (StockQuantity > 0 && Discount > 15) ? Brushes.White : Brushes.Black;
    }

    public partial class Order
    {
        public string ArticlesSummary
        {
            get
            {
                if (OrderProduct == null || !OrderProduct.Any())
                {
                    return "Нет позиций";
                }
                return string.Join(", ", OrderProduct.Select(op => $"{op.Product.Article} ({op.Quantity} шт.)"));
            }
        }
    }
}
