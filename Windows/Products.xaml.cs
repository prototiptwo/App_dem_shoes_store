using App_dem.Classes;
using App_dem.Model;
using System.Linq;
using System.Windows;

namespace App_dem.Windows
{
    public partial class Products : Window
    {
        public Products()
        {
            InitializeComponent();

            if (!AccessManager.canOpenAdmin())
            {
                MessageBox.Show("Нет доступа");
                new MainWindow().Show();
                Close();
                return;
            }

            txtCurrentUser.Text = User.lastUser.ФИО;
            loadProducts();
        }

        private void loadProducts()
        {
            dgProducts.ItemsSource = DataBase.Context.Товар.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEditProductWindow window = new AddEditProductWindow();
            if (window.ShowDialog() == true)
            {
                loadProducts();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            Товар currentProduct = dgProducts.SelectedItem as Товар;
            if (currentProduct == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            AddEditProductWindow window = new AddEditProductWindow(currentProduct);
            if (window.ShowDialog() == true)
            {
                loadProducts();
            }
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
