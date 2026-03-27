using App_dem.Classes;
using System.Windows;

namespace App_dem.Windows
{
    public partial class MenuEmp : Window
    {
        public MenuEmp()
        {
            InitializeComponent();

            if (!AccessManager.isAdmin() && !AccessManager.isManager())
            {
                new MainWindow().Show();
                Close();
                return;
            }

            txtUserInfo.Text = User.lastUser.ФИО + "\n" + User.lastUser.Роль;
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            if (AccessManager.isAdmin())
            {
                new Products().Show();
            }
            else
            {
                new ProductsManager().Show();
            }

            Close();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            new OrdersWindow().Show();
            Close();
        }

        private void BtnExitUser_Click(object sender, RoutedEventArgs e)
        {
            User.logout();
            new MainWindow().Show();
            Close();
        }
    }
}
