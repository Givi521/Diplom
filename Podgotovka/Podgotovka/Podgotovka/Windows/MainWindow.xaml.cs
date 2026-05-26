using Podgotovka.Classes;
using Podgotovka.Windows;
using System;
using System.Windows;

namespace Podgotovka
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnEnterClick(object sender, RoutedEventArgs e)
        {
            Auth(txtLogin.Text, txtPassword.Password);
        }

        private void btnGuestClick(object sender, RoutedEventArgs e)
        {
            Auth("Гость", "Гость");
        }

        private void Auth(string login, string pass)
        {
            Пользователь currentUser = User.GetUser(login, pass);

            if (currentUser == null)
            {
                MessageBox.Show("Данные не найдены", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show($"Добро пожаловать, {currentUser.ФИО}!",
                "Вход", MessageBoxButton.OK, MessageBoxImage.Information);

            Window window;

            switch (currentUser.Роль)
            {
                case "Администратор":
                case "Менеджер":
                    window = new MenuEmp();
                    this.Close();
                    break;
                case "Авторизированный клиент":
                    window = new ProductsSimple();
                    this.Close();
                    break;
                default:
                    window = new ProductsSimple();
                    this.Close();
                    break;
            }

            window.ShowDialog();
        }
    }
}