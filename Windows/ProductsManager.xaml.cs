using App_dem.Classes;
using App_dem.Model;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace App_dem.Windows
{
    public partial class ProductsManager : Window
    {
        private List<Товар> _allProducts;
        private List<Товар> _filteredProducts;

        public ProductsManager()
        {
            InitializeComponent();

            if (!AccessManager.canOpenManager())
            {
                MessageBox.Show("Нет доступа");
                new MainWindow().Show();
                Close();
                return;
            }

            txtCurrentUser.Text = User.lastUser.ФИО;

            LoadProducts();
            LoadSuppliers();

            txtSearchText.TextChanged += TxtSearchText_TextChanged;
            cmbSuppliers.SelectionChanged += CmbSuppliers_SelectionChanged;
        }

        private void LoadProducts()
        {
            _allProducts = DataBase.Context.Товар.ToList();
            _filteredProducts = new List<Товар>(_allProducts);
            icProducts.ItemsSource = _filteredProducts;
        }

        private void LoadSuppliers()
        {
            var suppliers = _allProducts
                .Where(p => !string.IsNullOrEmpty(p.Поставщик))
                .Select(p => p.Поставщик)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            suppliers.Insert(0, "Все поставщики");
            cmbSuppliers.ItemsSource = suppliers;
            cmbSuppliers.SelectedIndex = 0;
        }

        private void TxtSearchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CmbSuppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string searchText = txtSearchText.Text == null ? "" : txtSearchText.Text.ToLower().Trim();
            string selectedSupplier = cmbSuppliers.SelectedItem == null ? "" : cmbSuppliers.SelectedItem.ToString();

            var query = _allProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var terms = searchText.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                query = query.Where(p => terms.All(t =>
                    ($"{p.Артикул} {p.Наименование} {p.Единица} {p.Поставщик} {p.Производитель} {p.Категория} {p.Описание}")
                    .ToLower()
                    .Contains(t)));
            }

            if (!string.IsNullOrEmpty(selectedSupplier) && selectedSupplier != "Все поставщики")
            {
                query = query.Where(p => p.Поставщик == selectedSupplier);
            }

            _filteredProducts = query.ToList();
            ApplyCurrentSort();
        }

        private void ApplyCurrentSort()
        {
            RadioButton selectedRadio = FindSelectedSortRadio();

            if (selectedRadio != null)
            {
                switch (selectedRadio.Content.ToString())
                {
                    case "А-Я":
                        _filteredProducts = _filteredProducts.OrderBy(p => p.Наименование).ToList();
                        break;
                    case "Я-А":
                        _filteredProducts = _filteredProducts.OrderByDescending(p => p.Наименование).ToList();
                        break;
                }
            }

            icProducts.ItemsSource = null;
            icProducts.ItemsSource = _filteredProducts;
        }

        private RadioButton FindSelectedSortRadio()
        {
            foreach (var child in ((Panel)cmbSuppliers.Parent).Children)
            {
                if (child is RadioButton rb && rb.IsChecked == true)
                {
                    return rb;
                }
            }
            return null;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            ApplyCurrentSort();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEditProductWindow window = new AddEditProductWindow();
            if (window.ShowDialog() == true)
            {
                LoadProducts();
                LoadSuppliers();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            Товар currentProduct = icProducts.SelectedItem as Товар;
            if (currentProduct == null)
            {
                MessageBox.Show("Выберите товар для редактирования");
                return;
            }

            AddEditProductWindow window = new AddEditProductWindow(currentProduct);
            if (window.ShowDialog() == true)
            {
                LoadProducts();
                LoadSuppliers();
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
