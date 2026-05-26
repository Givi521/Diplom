using Podgotovka.Classes;
using System.Linq;
using System.Windows;

namespace Podgotovka.Windows
{
    public partial class ProductsSimple : Window
    {
        public ProductsSimple()
        {
            InitializeComponent();

            if (User.LastUser != null)
            {
                txtCurrentUser.Text = User.LastUser.ФИО;

                if (User.LastUser.Роль == "Администратор" || User.LastUser.Роль == "Менеджер")
                {
                    btnBack.Visibility = Visibility.Visible;
                }
            }

            LoadProducts();
        }

        private void LoadProducts()
        {
            icProducts.ItemsSource = DB.Context.Товар.ToList();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MenuEmp menu = new MenuEmp();
            menu.Show();
            this.Close();
        }

        private void btnExitUser_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}