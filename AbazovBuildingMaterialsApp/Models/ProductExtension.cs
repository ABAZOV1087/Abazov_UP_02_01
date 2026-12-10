using System;
using System.IO;
using System.Windows;
using System.Windows.Media;

namespace AbazovBuildingMaterialsApp
{
    public partial class Product
    {
        public string ImagePath
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Photo))
                {
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", Photo);
                    if (File.Exists(fullPath))
                        return fullPath;
                }
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "picture.png");
            }
        }

        public Brush RowBackground
        {
            get
            {
                if (StockQuantity == 0)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#ADD8E6");
                if (Discount > 12)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#F4A460");
                return Brushes.White;
            }
        }

        public bool HasDiscount => Discount > 0;

        public Visibility OldPriceVisibility => HasDiscount ? Visibility.Visible : Visibility.Collapsed;

        public decimal FinalPrice => HasDiscount ? Math.Round(Price * (100 - Discount) / 100m, 2) : Price;

        public string DisplayPriceText => $"{FinalPrice:N2} руб.";
    }
}
