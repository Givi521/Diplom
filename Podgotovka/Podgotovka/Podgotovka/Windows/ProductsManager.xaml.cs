using Podgotovka.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Podgotovka.Windows
{
    public partial class ProductsManager : Window
    {
        private List<Товар> _allProducts;
        private List<Товар> _filteredProducts;
        private string currentSort = "";

        public ProductsManager()
        {
            InitializeComponent();

            if (User.LastUser != null)
                txtCurrentUser.Text = User.LastUser.ФИО;

            LoadProducts();
            LoadSuppliers();

            txtSearchText.TextChanged += txtSearchText_TextChanged;
            cmbSuppliers.SelectionChanged += cmbSuppliers_SelectionChanged;
        }

        private void LoadProducts()
        {
            _allProducts = DB.Context.Товар.ToList();
            _filteredProducts = new List<Товар>(_allProducts);
            ApplyCurrentSort();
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

        private void txtSearchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cmbSuppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string searchText = txtSearchText.Text?.ToLower().Trim() ?? "";
            string selectedSupplier = cmbSuppliers.SelectedItem?.ToString();

            var query = _allProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var terms = searchText.Split(' ');
                terms = terms.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
                query = query.Where(p => terms.All(t =>
                    (p.Артикул?.ToLower().Contains(t) ?? false) ||
                    (p.НаименованиеТовара?.ToLower().Contains(t) ?? false) ||
                    (p.ЕдиницаИзмерения?.ToLower().Contains(t) ?? false) ||
                    (p.Поставщик?.ToLower().Contains(t) ?? false) ||
                    (p.Производитель?.ToLower().Contains(t) ?? false) ||
                    (p.КатегорияТовара?.ToLower().Contains(t) ?? false) ||
                    (p.ОписаниеТовара?.ToLower().Contains(t) ?? false)
                ));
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
            if (currentSort == "asc")
            {
                _filteredProducts = _filteredProducts
                    .OrderBy(p => p.КоличествоНаСкладе)
                    .ToList();
            }
            else if (currentSort == "desc")
            {
                _filteredProducts = _filteredProducts
                    .OrderByDescending(p => p.КоличествоНаСкладе)
                    .ToList();
            }

            icProducts.ItemsSource = null;
            icProducts.ItemsSource = _filteredProducts;
        }

        private void Sort_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Content.ToString() == "По возрастанию")
                currentSort = "asc";
            else if (rb.Content.ToString() == "По убыванию")
                currentSort = "desc";

            ApplyCurrentSort();
        }

        private void btnBackUser_Click(object sender, RoutedEventArgs e)
        {
            MenuEmp menu = new MenuEmp();
            menu.Show();
            this.Close();
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            ProductAddEdit addEditWindow = new ProductAddEdit();
            addEditWindow.ShowDialog();
            RefreshData();
        }

        private void Product_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Border border = sender as Border;
            Товар selectedProduct = border?.DataContext as Товар;

            if (selectedProduct != null)
            {
                ProductAddEdit addEditWindow = new ProductAddEdit(selectedProduct);
                addEditWindow.ShowDialog();
                RefreshData();
            }
        }

        private void RefreshData()
        {
            LoadProducts();
            LoadSuppliers();
            ApplyFilters();
        }
    }
}