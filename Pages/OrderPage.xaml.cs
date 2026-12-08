using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bike_Demka.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        private bool IsAdmin => Core.user != null && Core.user.Role == 1;

        public OrderPage()
        {
            InitializeComponent();

            AddButton.Visibility = IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            LoadOrders();
        }

        private void LoadOrders()
        {
            OrdersList.ItemsSource = Core.Context.Order
                .Include("User")
                .Include("Status")
                .Include("PVZ")
                .OrderByDescending(x => x.StartDate)
                .ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin)
                return;

            OrderEditWindow window = new OrderEditWindow
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true)
                LoadOrders();
        }

        private void OrdersGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!IsAdmin)
                return;

            Order order = OrdersList.SelectedItem as Order;

            if (order == null)
                return;

            OrderEditWindow window = new OrderEditWindow(order)
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true)
                LoadOrders();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin)
                return;

            Order order = OrdersList.SelectedItem as Order;

            if (order == null)
            {
                MessageBox.Show("Выберите заказ для удаления!");
                return;
            }

            if (MessageBox.Show(
                "Удалить выбранный заказ вместе со всеми его товарами?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                var orderProducts = order.OrderProduct.ToList();
                Core.Context.OrderProduct.RemoveRange(orderProducts);
                Core.Context.Order.Remove(order);
                Core.Context.SaveChanges();

                MessageBox.Show("Заказ успешно удалён!");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления заказа: " + ex.Message);
            }
        }
    }
}