using Obuv;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Obuv
{
    public partial class Products
    {
        public static string ImagesFolder => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        public ImageSource ProductImage
        {
            get
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(Photo))
                    {
                        
                        string localPath = Path.Combine(ImagesFolder, Path.GetFileName(Photo));
                        if (File.Exists(localPath))
                        {
                            BitmapImage bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.UriSource = new Uri(localPath, UriKind.Absolute);
                            bitmap.EndInit();
                            return bitmap;
                        }

                        return new BitmapImage(new Uri($"pack://application:,,,/Resources/{Path.GetFileName(Photo)}", UriKind.Absolute));
                    }
                }
                catch { }

                return new BitmapImage(new Uri("pack://application:,,,/Resources/picture.png", UriKind.Absolute));
            }
        }

        public int TotalStock
        {
            get
            {
                if (ProductSizes == null || !ProductSizes.Any())
                    return 0;
                return ProductSizes.Sum(s => s.StockQuantity);
            }
        }

        public bool HasDiscount => Discount > 0;
        public Visibility DiscountVisibility => HasDiscount ? Visibility.Visible : Visibility.Collapsed;

        public decimal FinalPrice => HasDiscount ? Price * (100 - Discount) / 100m : Price;
        public string OldPriceText => $"{Price:N2} руб.";
        public string FinalPriceText => $"{FinalPrice:N2} руб.";

        public Brush CardBackground
        {
            get
            {
                if (Discount > 15)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#2E8B57");
                if (TotalStock == 0)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#ADD8E6");
                return Brushes.White;
            }
        }
    }
}
