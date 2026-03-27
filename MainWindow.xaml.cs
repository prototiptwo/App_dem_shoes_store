using App_dem.Classes;
using App_dem.Model;
using System.Windows;

namespace App_dem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            auth(txtLogin.Text.Trim(), txtPass.Password.Trim());
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            User.logout();
            new Windows.ProductsSimple().Show();
            Close();
        }

        private void auth(string login, string pass)
        {
            Пользователь currentUser = User.getUser(login, pass);

            if (currentUser == null)
            {
                MessageBox.Show("Данные не найдены", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Добро пожаловать, " + currentUser.ФИО + "!", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);

            Window window;

            switch (currentUser.Роль)
            {
                case "Администратор":
                case "Менеджер":
                    window = new Windows.MenuEmp();
                    break;
                case "Авторизированный клиент":
                    window = new Windows.ProductsIC();
                    break;
                default:
                    window = new Windows.ProductsSimple();
                    break;
            }

            window.Show();
            Close();
        }
    }
}
