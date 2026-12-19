using Obuv;
using System;
using System.Linq;
using System.Windows;

namespace Obuv
{
    public partial class OrderEditWindow : Window
    {
        private Orders _currentOrder;
        private bool _isNew;

        public OrderEditWindow(Orders order)
        {
            InitializeComponent();

            ProductCombo.ItemsSource = AppData.Context.Products.ToList();
            StatusCombo.ItemsSource = AppData.Context.OrderStatuses.ToList();
            PickupPointCombo.ItemsSource = AppData.Context.PickupPoints.ToList();

            if (order == null)
            {
                _isNew = true;
                _currentOrder = new Orders();
                TitleText.Text = "Добавление нового заказа";
                OrderDatePicker.SelectedDate = DateTime.Today;
                DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(3);
                if (StatusCombo.Items.Count > 0) StatusCombo.SelectedIndex = 0;
            }
            else
            {
                _isNew = false;
                _currentOrder = order;
                TitleText.Text = $"Редактирование заказа №{order.ID}";

                StatusCombo.SelectedItem = order.OrderStatuses;
                PickupPointCombo.SelectedItem = order.PickupPoints;
                OrderDatePicker.SelectedDate = order.OrderDate;
                DeliveryDatePicker.SelectedDate = order.DeliveryDate;

                var firstItem = order.OrderItems.FirstOrDefault();
                if (firstItem != null)
                {
                    ProductCombo.SelectedItem = firstItem.Products;
                    QuantityBox.Text = firstItem.Quantity.ToString();
                }
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProductCombo.SelectedItem == null || StatusCombo.SelectedItem == null ||
                PickupPointCombo.SelectedItem == null || OrderDatePicker.SelectedDate == null ||
                DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля: артикул, статус заказа, адрес пункта выдачи, дату заказа и дату выдачи!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество товара должно быть целым положительным числом!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DeliveryDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var selectedProduct = (Products)ProductCombo.SelectedItem;
                _currentOrder.StatusID = ((OrderStatuses)StatusCombo.SelectedItem).ID;
                _currentOrder.PickupPointID = ((PickupPoints)PickupPointCombo.SelectedItem).ID;
                _currentOrder.OrderDate = OrderDatePicker.SelectedDate.Value;
                _currentOrder.DeliveryDate = DeliveryDatePicker.SelectedDate.Value;

                if (_isNew)
                {
                    // Генерируем 3-значный код получения и привязываем клиента
                    Random rnd = new Random();
                    _currentOrder.PickupCode = rnd.Next(100, 999);
                    var defaultClient = AppData.Context.Users.FirstOrDefault(u => u.RoleID == 1) ?? AppData.CurrentUser;
                    _currentOrder.ClientID = defaultClient.ID;

                    AppData.Context.Orders.Add(_currentOrder);
                    AppData.Context.SaveChanges();

                    AppData.Context.OrderItems.Add(new OrderItems
                    {
                        OrderID = _currentOrder.ID,
                        Article = selectedProduct.Article,
                        Quantity = quantity
                    });
                }
                else
                {
                    var existingItem = _currentOrder.OrderItems.FirstOrDefault();
                    if (existingItem != null)
                    {
                        existingItem.Article = selectedProduct.Article;
                        existingItem.Quantity = quantity;
                    }
                    else
                    {
                        AppData.Context.OrderItems.Add(new OrderItems
                        {
                            OrderID = _currentOrder.ID,
                            Article = selectedProduct.Article,
                            Quantity = quantity
                        });
                    }
                }

                AppData.Context.SaveChanges();
                MessageBox.Show("Заказ успешно сохранен!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
