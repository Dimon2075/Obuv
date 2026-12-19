using Obuv;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Obuv
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ConfigureRoleAccess();
            LoadSuppliers();
            UpdateProducts();
        }

        private void ConfigureRoleAccess()
        {
            if (AppData.CurrentUser == null)
            {
                UserFullNameText.Text = "Гость";
                RoleInfoText.Text = "Режим просмотра: Гость (только каталог товаров)";
                return;
            }

            UserFullNameText.Text = AppData.CurrentUser.FullName;

            switch (AppData.CurrentUser.RoleID)
            {
                case 1:
                    RoleInfoText.Text = "Роль: Авторизованный клиент";
                    break;
                case 3:
                    RoleInfoText.Text = "Роль: Менеджер";
                    OrdersBtn.Visibility = Visibility.Visible;
                    FilterPanel.Visibility = Visibility.Visible;
                    break;
                case 2:
                    RoleInfoText.Text = "Роль: Администратор";
                    OrdersBtn.Visibility = Visibility.Visible;
                    FilterPanel.Visibility = Visibility.Visible;
                    AddProductBtn.Visibility = Visibility.Visible;
                    EditProductBtn.Visibility = Visibility.Visible;
                    DeleteProductBtn.Visibility = Visibility.Visible;
                    break;
            }

        }

        private void LoadSuppliers()
        {
            var suppliers = AppData.Context.Suppliers.ToList();
            suppliers.Insert(0, new Suppliers { ID = 0, Name = "Все поставщики" });
            SupplierComboBox.ItemsSource = suppliers;
            SupplierComboBox.SelectedIndex = 0;
        }

        public void UpdateProducts()
        {
            var allProducts = AppData.Context.Products.ToList();
            int totalCount = allProducts.Count;

            IEnumerable<Products> filtered = allProducts;

            // 1. Поиск по текстовым полям
            if (SearchTextBox != null && !string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                string query = SearchTextBox.Text.Trim().ToLower();
                filtered = filtered.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(query)) ||
                    (p.Description != null && p.Description.ToLower().Contains(query)) ||
                    (p.Manufactures != null && p.Manufactures.Name.ToLower().Contains(query)) ||
                    (p.Suppliers != null && p.Suppliers.Name.ToLower().Contains(query)) ||
                    (p.Categories != null && p.Categories.Name.ToLower().Contains(query)) ||
                    (p.Article != null && p.Article.ToLower().Contains(query)));
            }

            // 2. Фильтрация по поставщику
            if (SupplierComboBox != null && SupplierComboBox.SelectedItem is Suppliers selectedSupplier && selectedSupplier.ID != 0)
            {
                filtered = filtered.Where(p => p.SupplierID == selectedSupplier.ID);
            }

            // 3. Сортировка по количеству на складе
            if (SortComboBox != null)
            {
                if (SortComboBox.SelectedIndex == 1)
                    filtered = filtered.OrderBy(p => p.TotalStock);
                else if (SortComboBox.SelectedIndex == 2)
                    filtered = filtered.OrderByDescending(p => p.TotalStock);
            }

            var resultList = filtered.ToList();
            ProductsListView.ItemsSource = resultList;
            CountTextBlock.Text = $"Показано: {resultList.Count} из {totalCount}";
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (IsLoaded)
                UpdateProducts();
        }

        

        private void DeleteProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!(ProductsListView.SelectedItem is Products selectedProduct))
            {
                MessageBox.Show("Выберите товар из списка для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (AppData.Context.OrderItems.Any(oi => oi.Article == selectedProduct.Article))
            {
                MessageBox.Show("Невозможно удалить товар, так как он присутствует в оформленных заказах!", "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show($"Удалить товар «{selectedProduct.Name}» (артикул {selectedProduct.Article})?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var sizes = AppData.Context.ProductSizes.Where(s => s.Article == selectedProduct.Article).ToList();
                AppData.Context.ProductSizes.RemoveRange(sizes);

                AppData.Context.Products.Remove(selectedProduct);
                AppData.Context.SaveChanges();
                UpdateProducts();
            }
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWindow = new OrdersWindow();
            ordersWindow.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            AppData.CurrentUser = null;
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private ProductEditWindow _editWindow;

        private void OpenEditWindow(Products product)
        {
            if (_editWindow != null && _editWindow.IsLoaded)
            {
                MessageBox.Show("Окно добавления/редактирования товара уже открыто. Завершите работу с ним перед открытием нового.",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                _editWindow.Activate();
                return;
            }

            _editWindow = new ProductEditWindow(product);
            _editWindow.Closed += (s, args) =>
            {
                _editWindow = null;
                UpdateProducts(); 
            };
            _editWindow.Show();
        }

        private void AddProductBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow(null);
        }

        private void EditProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem is Products selectedProduct)
                OpenEditWindow(selectedProduct);
            else
                MessageBox.Show("Выберите товар из списка для редактирования.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ProductsListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (AppData.CurrentUser != null && AppData.CurrentUser.RoleID == 2 && ProductsListView.SelectedItem is Products selectedProduct)
            {
                OpenEditWindow(selectedProduct);
            }
        }
    }
}
