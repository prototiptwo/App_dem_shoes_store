using App_dem.Classes;
using System.Linq;
using System.Windows;

namespace App_dem.Windows
{
    public partial class ProductsSimple : Window
    {
        public ProductsSimple()
        {
            InitializeComponent();

            if (User.lastUser == null)
                txtCurrentUser.Text = "Гость";
            else
                txtCurrentUser.Text = User.lastUser.ФИО;

            lvProducts.ItemsSource = DataBase.Context.Товар.ToList();
        }

        private void btnExitUser_Click(object sender, RoutedEventArgs e)
        {
            User.logout();
            new MainWindow().Show();
            Close();
        }

        private void BtnExitUser_Click(object sender, RoutedEventArgs e)
        {
            btnExitUser_Click(sender, e);
        }
    }
}
