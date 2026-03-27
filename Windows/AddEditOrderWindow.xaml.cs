using App_dem.Classes;
using App_dem.Model;
using System.Linq;
using System.Windows;

namespace App_dem.Windows
{
    public partial class AddEditOrderWindow : Window
    {
        private Заказ currentOrder;
        private bool isNew;

        public AddEditOrderWindow(Заказ order = null)
        {
            InitializeComponent();

            cmbAddress.ItemsSource = DataBase.Context.ПунктВыдачи.ToList();
            cmbStatus.ItemsSource = new string[] { "Новый", "В обработке", "Готов к выдаче", "Завершен", "Отменен" };

            if (order == null)
            {
                currentOrder = new Заказ();
                isNew = true;

                dpOrderDate.SelectedDate = System.DateTime.Now;
                dpDeliveryDate.SelectedDate = System.DateTime.Now.AddDays(3);
                cmbStatus.SelectedIndex = 0;
                currentOrder.КодСотрудника = User.lastUser == null ? 0 : User.lastUser.ID;
            }
            else
            {
                currentOrder = order;
                isNew = false;

                dpOrderDate.SelectedDate = currentOrder.ДатаЗаказа;
                dpDeliveryDate.SelectedDate = currentOrder.ДатаДоставки;
                cmbAddress.SelectedValue = currentOrder.АдресПункта;
                txtReceiveCode.Text = (currentOrder.КодПолучения ?? 0).ToString();
                cmbStatus.SelectedItem = currentOrder.Статус;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbAddress.SelectedValue == null)
            {
                MessageBox.Show("Выберите пункт выдачи");
                return;
            }

            int code;
            if (!int.TryParse(txtReceiveCode.Text, out code))
            {
                MessageBox.Show("Введите корректный код получения");
                return;
            }

            currentOrder.ДатаЗаказа = dpOrderDate.SelectedDate;
            currentOrder.ДатаДоставки = dpDeliveryDate.SelectedDate;
            currentOrder.АдресПункта = cmbAddress.SelectedValue.ToString();
            currentOrder.КодПолучения = code;
            currentOrder.Статус = cmbStatus.SelectedItem == null ? "Новый" : cmbStatus.SelectedItem.ToString();
            currentOrder.КодСотрудника = User.lastUser == null ? 0 : User.lastUser.ID;

            if (isNew)
            {
                int maxId = 0;
                if (DataBase.Context.Заказ.Any())
                {
                    maxId = DataBase.Context.Заказ.Max(o => o.ID);
                }
                currentOrder.ID = maxId + 1;
                DataBase.Context.Заказ.Add(currentOrder);
            }

            DataBase.Context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
