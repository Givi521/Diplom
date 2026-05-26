using Podgotovka.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Podgotovka.Windows
{
    public partial class OrdersManager : Window
    {
        private List<Заказ> _allOrders;
        private List<Заказ> _filteredOrders;

        public OrdersManager()
        {
            InitializeComponent();

            if (User.LastUser != null)
                txtCurrentUser.Text = User.LastUser.ФИО;

            LoadOrders();
            LoadStatuses();
        }

        private void LoadOrders()
        {
            _allOrders = DB.Context.Заказ.ToList();
            _filteredOrders = new List<Заказ>(_allOrders);
            ApplyFilters();
        }

        private void LoadStatuses()
        {
            var statuses = _allOrders
                .Select(o => o.СтатусЗаказа)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            statuses.Insert(0, "Все статусы");
            cmbStatus.ItemsSource = statuses;
            cmbStatus.SelectedIndex = 0;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cmbStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string searchText = txtSearch.Text?.ToLower().Trim() ?? "";
            string selectedStatus = cmbStatus.SelectedItem?.ToString();

            var query = _allOrders.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(o =>
                    o.НомерЗаказа.ToString().Contains(searchText) ||
                    (o.АртикулЗаказа?.ToLower().Contains(searchText) ?? false)
                );
            }

            if (!string.IsNullOrEmpty(selectedStatus) && selectedStatus != "Все статусы")
            {
                query = query.Where(o => o.СтатусЗаказа == selectedStatus);
            }

            _filteredOrders = query.ToList();
            icOrders.ItemsSource = null;
            icOrders.ItemsSource = _filteredOrders;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MenuEmp menu = new MenuEmp();
            menu.Show();
            this.Close();
        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (User.LastUser.Роль != "Администратор")
            {
                MessageBox.Show("Добавлять заказы может только администратор",
                    "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderAddEdit addEditWindow = new OrderAddEdit();
            addEditWindow.ShowDialog();
            RefreshData();
        }

        private void Order_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (User.LastUser.Роль != "Администратор")
            {
                MessageBox.Show("Редактировать заказы может только администратор",
                    "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Border border = sender as Border;
            Заказ selectedOrder = border?.DataContext as Заказ;

            if (selectedOrder != null)
            {
                OrderAddEdit addEditWindow = new OrderAddEdit(selectedOrder);
                addEditWindow.ShowDialog();
                RefreshData();
            }
        }

        private void RefreshData()
        {
            LoadOrders();
            LoadStatuses();
        }
    }
}