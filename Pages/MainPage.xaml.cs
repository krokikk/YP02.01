
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Bike_Demka.Pages
{
    public partial class MainPage : Page
    {
        private ICollectionView productsView;

        public MainPage()
        {
            InitializeComponent();
            LoadUser();
            LoadFilterValues();
            LoadProducts();
        }

        // Настраиваем доступность функций в зависимости от роли пользователя.
        private void LoadUser()
        {
            if (Core.user == null)
            {
                UserLabel.Text = "Гость";
                ToolsPanel.Visibility = Visibility.Collapsed;
                OrdersButton.Visibility = Visibility.Collapsed;
                AddButton.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
                return;
            }

            UserLabel.Text = Core.user.Name;
            bool canManage = Core.user.RoleID == 1 || Core.user.RoleID == 2;
            ToolsPanel.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = Core.user.RoleID == 1 ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = Core.user.RoleID == 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadFilterValues()
        {
            FilterBox.Items.Clear();
            FilterBox.Items.Add("Все производители");

            var manufacturers = Core.Context.Manufacturer
                .Select(x => x.Name)
                .Distinct()
                .ToList();

            foreach (string name in manufacturers
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .OrderBy(x => x))
            {
                FilterBox.Items.Add(name);
            }

            FilterBox.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
             var products = Core.Context.Product.ToList();
            productsView = CollectionViewSource.GetDefaultView(products);
            ProductsList.ItemsSource = productsView;
            FiltersChanged(null, null);
        }

        private void FiltersChanged(object sender, RoutedEventArgs e)
        {
            if (productsView == null)
                return;

            productsView.Filter = item =>
            {
                var product = item as Product;
                if (product == null)
                    return false;

                // Поиск одновременно проверяет все текстовые поля товара и связанные справочники.
                string search = (SearchBox.Text ?? "").Trim();
                string allText =
                    (product.Articul ?? "") + " " +
                    (product.Name ?? "") + " " +
                    (product.Description ?? "") + " " +
                    (product.Unit ?? "") + " " +
                    (product.Category?.Name ?? "") + " " +
                    (product.Manufacturer?.Name ?? "") + " " +
                    (product.Provider?.Name ?? "");

                if (allText.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0)
                    return false;

                string selectedFilter = FilterBox.SelectedItem as string;
                if (!string.IsNullOrWhiteSpace(selectedFilter) &&
                    selectedFilter != "Все производители" &&
                    !string.Equals(product.Manufacturer?.Name, selectedFilter, StringComparison.OrdinalIgnoreCase))
                    return false;

                return true;
            };

            // Сортировка не сбрасывается при изменении поискового запроса или фильтра.
            // Сортировка товаров
            productsView.SortDescriptions.Clear();

            switch (SortBox.SelectedIndex)
            {
                case 1:
                    productsView.SortDescriptions.Add(
                        new SortDescription("Quantity", ListSortDirection.Ascending));
                    break;

                case 2:
                    productsView.SortDescriptions.Add(
                        new SortDescription("Quantity", ListSortDirection.Descending));
                    break;

                case 3:
                    productsView.SortDescriptions.Add(
                        new SortDescription("Price", ListSortDirection.Ascending));
                    break;

                case 4:
                    productsView.SortDescriptions.Add(
                        new SortDescription("Price", ListSortDirection.Descending));
                    break;

                case 5:
                    productsView.SortDescriptions.Add(
                        new SortDescription("Discount", ListSortDirection.Ascending));
                    break;

                case 6:
                    productsView.SortDescriptions.Add(
                        new SortDescription("Discount", ListSortDirection.Descending));
                    break;

                default:
                    productsView.SortDescriptions.Add(
                        new SortDescription("Articul", ListSortDirection.Ascending));
                    break;
            }

            productsView.Refresh();

            productsView.Refresh();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user == null)
            {
                NavigationService.Navigate(new AuthPage());
                return;
            }

            Core.user = null;
            NavigationService.Navigate(new AuthPage());
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user == null || (Core.user.RoleID != 1 && Core.user.RoleID != 2))
                return;

            NavigationService.Navigate(new OrderPage());
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user == null || Core.user.RoleID != 1)
            {
                MessageBox.Show("Добавлять товары может только администратор!");
                return;
            }

            ProductEditWindow window = new ProductEditWindow();

            if (window.ShowDialog() == true)
                LoadProducts();
        }

        private void Edit_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (Core.user == null || Core.user.RoleID != 1)
                return;

            Product product = ProductsList.SelectedItem as Product;

            if (product == null)
                return;

            ProductEditWindow window = new ProductEditWindow(product);

            if (window.ShowDialog() == true)
                LoadProducts();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user == null || Core.user.RoleID != 1)
                return;

            Product product = ProductsList.SelectedItem as Product;

            if (product == null)
            {
                MessageBox.Show("Выберите товар для удаления!");
                return;
            }

            // Проверяем, используется ли товар в заказах
            // Если используется, удаление запрещено
            bool hasOrders = Core.Context.OrderProduct.Any(x => x.ProductID == product.ID);

            if (hasOrders)
            {
                MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах!",
                    "Удаление невозможно", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Вы действительно хотите удалить товар?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Core.Context.Product.Remove(product);
                    Core.Context.SaveChanges();
                    MessageBox.Show("Товар успешно удалён!");
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }
    }
}
