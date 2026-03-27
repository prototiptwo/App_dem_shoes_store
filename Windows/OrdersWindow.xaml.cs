using App_dem.Classes;
using App_dem.Model;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace App_dem.Windows
{
    public partial class OrdersWindow : Window
    {
        private List<Заказ> allOrders;
        private List<Заказ> filteredOrders;

        public OrdersWindow()
        {
            InitializeComponent();

            if (!AccessManager.canOpenOrders())
            {
                MessageBox.Show("Нет доступа");
                new MainWindow().Show();
                Close();
                return;
            }

            txtCurrentUser.Text = User.lastUser.ФИО + " (" + User.lastUser.Роль + ")";

            loadOrders();
            loadStatuses();
        }

        private void loadOrders()
        {
            allOrders = DataBase.Context.Заказ.OrderByDescending(o => o.ID).ToList();
            filteredOrders = new List<Заказ>(allOrders);
            dgOrders.ItemsSource = filteredOrders;
        }

        private void loadStatuses()
        {
            var statuses = allOrders
                .Where(o => !string.IsNullOrEmpty(o.Статус))
                .Select(o => o.Статус)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            statuses.Insert(0, "Все статусы");
            cmbStatus.ItemsSource = statuses;
            cmbStatus.SelectedIndex = 0;
        }

        private void applyFilters()
        {
            string searchText = txtSearch.Text == null ? "" : txtSearch.Text.ToLower().Trim();
            string status = cmbStatus.SelectedItem == null ? "" : cmbStatus.SelectedItem.ToString();

            var query = allOrders.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(o =>
                    o.ID.ToString().Contains(searchText) ||
                    (!string.IsNullOrEmpty(o.АдресПункта) && o.АдресПункта.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrEmpty(o.Статус) && o.Статус.ToLower().Contains(searchText)) ||
                    ((o.КодСотрудника ?? 0).ToString().Contains(searchText)) ||
                    ((o.КодПолучения ?? 0).ToString().Contains(searchText)));
            }

            if (!string.IsNullOrEmpty(status) && status != "Все статусы")
            {
                query = query.Where(o => o.Статус == status);
            }

            filteredOrders = query.OrderByDescending(o => o.ID).ToList();
            dgOrders.ItemsSource = filteredOrders;
        }

        private Заказ getCurrentOrder()
        {
            return dgOrders.SelectedItem as Заказ;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            applyFilters();
        }

        private void CmbStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            applyFilters();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEditOrderWindow window = new AddEditOrderWindow();
            if (window.ShowDialog() == true)
            {
                loadOrders();
                loadStatuses();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            Заказ currentOrder = getCurrentOrder();
            if (currentOrder == null)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }

            AddEditOrderWindow window = new AddEditOrderWindow(currentOrder);
            if (window.ShowDialog() == true)
            {
                loadOrders();
                loadStatuses();
            }
        }

        private void BtnOrderProducts_Click(object sender, RoutedEventArgs e)
        {
            Заказ currentOrder = getCurrentOrder();
            if (currentOrder == null)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }

            new OrderProductsWindow(currentOrder.ID).ShowDialog();
        }

        private void BtnEditStatus_Click(object sender, RoutedEventArgs e)
        {
            Заказ currentOrder = getCurrentOrder();
            if (currentOrder == null)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }

            EditOrderStatusWindow window = new EditOrderStatusWindow(currentOrder.ID);
            if (window.ShowDialog() == true)
            {
                loadOrders();
                loadStatuses();
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            new MenuEmp().Show();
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
