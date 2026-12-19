using Microsoft.Win32;
using Obuv;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Obuv
{
    public partial class ProductEditWindow : Window
    {
        private Products _currentProduct;
        private bool _isNew;
        private string _selectedSourceImagePath;

        public ProductEditWindow(Products product)
        {
            InitializeComponent();

            CategoryCombo.ItemsSource = AppData.Context.Categories.ToList();
            ManufacturerCombo.ItemsSource = AppData.Context.Manufactures.ToList();
            SupplierCombo.ItemsSource = AppData.Context.Suppliers.ToList();

            if (product == null)
            {
                _isNew = true;
                _currentProduct = new Products();
                TitleText.Text = "Добавление нового товара";
                this.Title = "ООО «Обувь» — Добавление товара";
                IdPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                _isNew = false;
                _currentProduct = product;
                TitleText.Text = "Редактирование товара";
                this.Title = $"ООО «Обувь» — Редактирование ({product.Article})";

                IdPanel.Visibility = Visibility.Visible; // При редактировании ID только для чтения
                ArticleBox.Text = product.Article;
                NameBox.Text = product.Name;
                CategoryCombo.SelectedItem = product.Categories;
                ManufacturerCombo.SelectedItem = product.Manufactures;
                SupplierCombo.SelectedItem = product.Suppliers;
                PriceBox.Text = product.Price.ToString("0.00");
                StockBox.Text = product.TotalStock.ToString();
                DiscountBox.Text = product.Discount.ToString();
                UnitBox.Text = product.Unit;
                DescriptionBox.Text = product.Description;
                PreviewImage.Source = product.ProductImage;
            }
        }

        private void SelectImageBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите изображение товара",
                Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedSourceImagePath = dialog.FileName;
                BitmapImage preview = new BitmapImage();
                preview.BeginInit();
                preview.CacheOption = BitmapCacheOption.OnLoad;
                preview.UriSource = new Uri(_selectedSourceImagePath);
                preview.EndInit();
                PreviewImage.Source = preview;
            }
        }

        private string SaveResizedImage(string sourcePath, string article)
        {
            Directory.CreateDirectory(Products.ImagesFolder);

            BitmapImage original = new BitmapImage();
            original.BeginInit();
            original.CacheOption = BitmapCacheOption.OnLoad;
            original.UriSource = new Uri(sourcePath);
            original.EndInit();

            TransformedBitmap resized = new TransformedBitmap(original,
                new ScaleTransform(300.0 / original.PixelWidth, 200.0 / original.PixelHeight));

            string newFileName = $"{article}_{DateTime.Now:yyyyMMddHHmmss}.png";
            string destPath = Path.Combine(Products.ImagesFolder, newFileName);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(resized));
            using (FileStream fs = new FileStream(destPath, FileMode.Create))
            {
                encoder.Save(fs);
            }

            return newFileName;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || CategoryCombo.SelectedItem == null ||
                ManufacturerCombo.SelectedItem == null || SupplierCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните наименование, категорию, производителя и поставщика!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PriceBox.Text.Replace('.', ','), out decimal price) || price < 0)
            {
                MessageBox.Show("Стоимость товара должна быть неотрицательным числом (допускаются сотые части).",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Количество на складе должно быть целым неотрицательным числом!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(DiscountBox.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Действующая скидка должна быть от 0 до 100%.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_isNew)
                {
                    int nextNum = AppData.Context.Products.Count() + 1;
                    string generatedArticle = $"ART{nextNum:D3}";
                    while (AppData.Context.Products.Any(p => p.Article == generatedArticle))
                    {
                        nextNum++;
                        generatedArticle = $"ART{nextNum:D3}";
                    }
                    _currentProduct.Article = generatedArticle;
                    _currentProduct.SizeRange = "36-41";
                }

                if (!string.IsNullOrEmpty(_selectedSourceImagePath))
                {
                    string oldPhoto = _currentProduct.Photo;
                    string newPhotoName = SaveResizedImage(_selectedSourceImagePath, _currentProduct.Article);
                    _currentProduct.Photo = newPhotoName;

                    if (!string.IsNullOrWhiteSpace(oldPhoto))
                    {
                        string oldFullPath = Path.Combine(Products.ImagesFolder, Path.GetFileName(oldPhoto));
                        if (File.Exists(oldFullPath))
                            File.Delete(oldFullPath);
                    }
                }

                _currentProduct.Name = NameBox.Text.Trim();
                _currentProduct.CategoryID = ((Categories)CategoryCombo.SelectedItem).ID;
                _currentProduct.ManufacturerID = ((Manufactures)ManufacturerCombo.SelectedItem).ID;
                _currentProduct.SupplierID = ((Suppliers)SupplierCombo.SelectedItem).ID;
                _currentProduct.Price = Math.Round(price, 2);
                _currentProduct.Discount = discount;
                _currentProduct.Unit = string.IsNullOrWhiteSpace(UnitBox.Text) ? "шт." : UnitBox.Text.Trim();
                _currentProduct.Description = DescriptionBox.Text.Trim();

                if (_isNew)
                {
                    AppData.Context.Products.Add(_currentProduct);
                    AppData.Context.ProductSizes.Add(new ProductSizes
                    {
                        Article = _currentProduct.Article,
                        AvailavleSize = 38,
                        StockQuantity = stock
                    });
                }
                else
                {
                    var sizeRecord = _currentProduct.ProductSizes.FirstOrDefault();
                    if (sizeRecord != null)
                    {
                        int diff = stock - _currentProduct.TotalStock;
                        sizeRecord.StockQuantity = Math.Max(0, sizeRecord.StockQuantity + diff);
                    }
                    else
                    {
                        AppData.Context.ProductSizes.Add(new ProductSizes
                        {
                            Article = _currentProduct.Article,
                            AvailavleSize = 38,
                            StockQuantity = stock
                        });
                    }
                }

                AppData.Context.SaveChanges();
                MessageBox.Show("Данные товара успешно сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
