using App_dem.Classes;
using System.Linq;
using System.Windows;

namespace App_dem.Windows
{
    public partial class ProductsIC : Window
    {
        public ProductsIC()
        {
            InitializeComponent();

            if (!AccessManager.canOpenClient())
            {
                MessageBox.Show("Нет доступа");
                new MainWindow().Show();
                Close();
                return;
            }

            icProducts.ItemsSource = DataBase.Context.Товар.ToList();
            txtCurrentUser.Text = User.lastUser.ФИО;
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
