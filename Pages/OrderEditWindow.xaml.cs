using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Bike_Demka.Pages
{
    public partial class OrderEditWindow : Window
    {
        private readonly Order editingOrder;

        public OrderEditWindow(Order order = null)
        {
            InitializeComponent();

            if (Core.user == null || Core.user.RoleID != 1)
            {
                MessageBox.Show("Редактировать заказы может только администратор!");
                Close();
                return;
            }

            editingOrder = order;

            ClientBox.ItemsSource = Core.Context.User
                .Where(x => x.RoleID == 3)
                .ToList();

            StatusBox.ItemsSource = Core.Context.Status.ToList();

            if (editingOrder != null)
            {
                // Если заказ передан в конструктор, открываем режим редактирования.
                WindowTitle.Text = "Редактирование заказа";
                LoadOrder();
            }
            else
            {
                // Если заказ не передан, открываем режим создания нового заказа.
                WindowTitle.Text = "Добавление заказа";
                StartDatePicker.SelectedDate = DateTime.Today;
            }
        }

        private void LoadOrder()
        {
            CodeBox.Text = editingOrder.Code.ToString();
            ClientBox.SelectedValue = editingOrder.UserID;
            StatusBox.SelectedValue = editingOrder.StatusID;
            PVZBox.Text = editingOrder.PickUpPoint.Address;
            StartDatePicker.SelectedDate = editingOrder.DateOfOrder;
            EndDatePicker.SelectedDate = editingOrder.DateOfDelivery;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user == null || Core.user.RoleID != 1)
            {
                MessageBox.Show("Сохранять заказы может только администратор!");
                return;
            }

            if (!int.TryParse(CodeBox.Text.Trim(), out int code))
            {
                MessageBox.Show("Введите корректный номер заказа!");
                return;
            }

            if (ClientBox.SelectedValue == null ||
                StatusBox.SelectedValue == null ||
                StartDatePicker.SelectedDate == null ||
                EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            DateTime startDate = StartDatePicker.SelectedDate.Value;
            DateTime endDate = EndDatePicker.SelectedDate.Value;

            if (endDate < startDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа!");
                return;
            }

            string pvzAddress = PVZBox.Text.Trim();
            var selectedPVZ = Core.Context.PickUpPoint.FirstOrDefault(x => x.Address == pvzAddress);

            if (selectedPVZ == null)
            {
                MessageBox.Show("Пункт выдачи с таким адресом не найден!");
                return;
            }

            try
            {
                Order order;

                if (editingOrder == null)
                {
                    order = new Order();
                    Core.Context.Order.Add(order);
                }
                else
                {
                    order = editingOrder;
                }

                order.Code = Convert.ToString(code);
                order.UserID = (int)ClientBox.SelectedValue;
                order.StatusID = (int)StatusBox.SelectedValue;
                order.PickUpPointID = selectedPVZ.ID;
                order.DateOfOrder = startDate;
                order.DateOfDelivery = endDate;

                Core.Context.SaveChanges();

                MessageBox.Show("Заказ успешно сохранён!");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения заказа: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}