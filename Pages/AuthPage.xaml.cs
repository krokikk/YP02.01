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
        public partial class AuthPage : Page
        {
            public AuthPage()
            {
                InitializeComponent();
            }

            private void Button_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(LoginTB.Text) ||
                    string.IsNullOrWhiteSpace(PasswordTB.Text))
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }

                var currentUser = Core.Context.User.FirstOrDefault(u => u.Login == LoginTB.Text);

                if (currentUser == null)
                {
                    MessageBox.Show("Пользователь с таким логином не найден!");
                    return;
                }

                if (currentUser.Password != PasswordTB.Text)
                {
                    MessageBox.Show("Неверный пароль!");
                    return;
                }

                Core.user = currentUser;

                switch (currentUser.RoleID)
                {
                    case 1:
                        MessageBox.Show("Вы вошли как администратор!");
                        break;

                    case 2:
                        MessageBox.Show("Вы вошли как менеджер!");
                        break;

                    case 3:
                        MessageBox.Show("Вы вошли как пользователь!");
                        break;

                    default:
                        MessageBox.Show("Неизвестная роль пользователя!");
                        Core.user = null;
                        return;
                }

                NavigationService.Navigate(new MainPage());
            }

            private void Button_Click_1(object sender, RoutedEventArgs e)
            {
                NavigationService.Navigate(new MainPage());
            }
        }
    }
