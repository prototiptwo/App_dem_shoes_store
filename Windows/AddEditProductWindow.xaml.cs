using App_dem.Classes;
using App_dem.Model;
using System.Windows;

namespace App_dem.Windows
{
    public partial class AddEditProductWindow : Window
    {
        private Товар currentProduct;
        private bool isNew;

        public AddEditProductWindow(Товар product = null)
        {
            InitializeComponent();

            if (product == null)
            {
                currentProduct = new Товар();
                isNew = true;
            }
            else
            {
                currentProduct = product;
                isNew = false;

                txtName.Text = currentProduct.Наименование;
                txtArticle.Text = currentProduct.Артикул;
                txtSupplier.Text = currentProduct.Поставщик;
                txtPrice.Text = currentProduct.Цена.ToString();
                txtQuantity.Text = currentProduct.Количество.ToString();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            currentProduct.Наименование = txtName.Text.Trim();
            currentProduct.Артикул = txtArticle.Text.Trim();
            currentProduct.Поставщик = txtSupplier.Text.Trim();

            decimal price;
            if (decimal.TryParse(txtPrice.Text, out price))
            {
                currentProduct.Цена = price;
            }

            int quantity;
            if (int.TryParse(txtQuantity.Text, out quantity))
            {
                currentProduct.Количество = quantity;
            }

            if (isNew)
            {
                DataBase.Context.Товар.Add(currentProduct);
            }

            DataBase.Context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}
