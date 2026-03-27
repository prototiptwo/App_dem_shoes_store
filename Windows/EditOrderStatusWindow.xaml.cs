using App_dem.Classes;
using App_dem.Model;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace App_dem.Windows
{
    public partial class EditOrderStatusWindow : Window
    {
        private Заказ currentOrder;

        public EditOrderStatusWindow(int orderId)
        {
            InitializeComponent();

            if (!AccessManager.canOpenOrders())
            {
                MessageBox.Show("Нет доступа");
                Close();
                return;
            }

            currentOrder = DataBase.Context.Заказ.FirstOrDefault(o => o.ID == orderId);
            if (currentOrder == null)
            {
                MessageBox.Show("Заказ не найден");
                Close();
                return;
            }

            txtOrderNumber.Text = "Заказ №" + currentOrder.ID;
            txtCurrentStatus.Text = currentOrder.Статус;

            loadStatuses();
        }

        private void loadStatuses()
        {
            List<string> statuses = new List<string>
            {
                "Новый",
                "В обработке",
                "Готов к выдаче",
                "Завершен",
                "Отменен"
            };

            cmbNewStatus.ItemsSource = statuses;
            cmbNewStatus.SelectedItem = currentOrder.Статус;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbNewStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус");
                return;
            }

            currentOrder.Статус = cmbNewStatus.SelectedItem.ToString();
            DataBase.Context.SaveChanges();
            MessageBox.Show("Статус заказа изменён");
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
