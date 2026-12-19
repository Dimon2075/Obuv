using Obuv;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Obuv
{
    public partial class OrdersWindow : Window
    {
        private OrderEditWindow _editOrderWindow;

        public OrdersWindow()
        {
            InitializeComponent();

            if (AppData.CurrentUser != null && AppData.CurrentUser.RoleID == 2)
            {
                AdminPanel.Visibility = Visibility.Visible;
            }

            LoadOrders();
        }

        public void LoadOrders()
        {
            OrdersListView.ItemsSource = AppData.Context.Orders.ToList();
        }

        private void OpenOrderEditWindow(Orders order)
        {
            if (AppData.CurrentUser == null || AppData.CurrentUser.RoleID != 2)
                return;

            if (_editOrderWindow != null && _editOrderWindow.IsLoaded)
            {
                MessageBox.Show("Окно добавления/редактирования заказа уже открыто.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                _editOrderWindow.Activate();
                return;
            }

            _editOrderWindow = new OrderEditWindow(order);
            _editOrderWindow.Closed += (s, e) =>
            {
                _editOrderWindow = null;
                LoadOrders();
            };
            _editOrderWindow.Show();
        }

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenOrderEditWindow(null);
        }

        private void OrdersListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrdersListView.SelectedItem is Orders selectedOrder)
            {
                OpenOrderEditWindow(selectedOrder);
            }
        }

        private void DeleteOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!(OrdersListView.SelectedItem is Orders selectedOrder))
            {
                MessageBox.Show("Выберите заказ в списке для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить заказ №{selectedOrder.ID}?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Сначала удаляем позиции заказа из OrderItems, чтобы не нарушить внешний ключ
                var items = AppData.Context.OrderItems.Where(oi => oi.OrderID == selectedOrder.ID).ToList();
                AppData.Context.OrderItems.RemoveRange(items);

                AppData.Context.Orders.Remove(selectedOrder);
                AppData.Context.SaveChanges();
                LoadOrders();
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
