using App_dem.Classes;
using System.Linq;
using System.Windows;

namespace App_dem.Windows
{
    public partial class OrderProductsWindow : Window
    {
        private int orderId;

        public OrderProductsWindow(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;

            if (!AccessManager.canOpenOrders())
            {
                MessageBox.Show("Нет доступа");
                Close();
                return;
            }

            loadOrderProducts();
        }

        private void loadOrderProducts()
        {
            var currentOrder = DataBase.Context.Заказ.FirstOrDefault(o => o.ID == orderId);

            if (currentOrder == null)
            {
                MessageBox.Show("Заказ не найден");
                Close();
                return;
            }

            txtOrderInfo.Text = "Состав заказа №" + currentOrder.ID;

            var items = (from zt in DataBase.Context.ЗаказТовар
                         join t in DataBase.Context.Товар on zt.Артикул equals t.Артикул
                         where zt.НомерЗаказа == orderId
                         select new
                         {
                             Артикул = t.Артикул,
                             Наименование = t.Наименование,
                             Цена = t.Цена ?? 0,
                             Количество = zt.Количество ?? 0,
                             Сумма = (t.Цена ?? 0) * (zt.Количество ?? 0)
                         }).ToList();

            dgOrderProducts.ItemsSource = items;
            txtTotal.Text = "Итого: " + items.Sum(i => i.Сумма).ToString("N2") + " ₽";
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
