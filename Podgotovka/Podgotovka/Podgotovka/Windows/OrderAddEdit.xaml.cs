using Podgotovka.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Podgotovka.Windows
{
    public partial class OrderAddEdit : Window
    {
        private bool isAdd = false;
        private Заказ order;
        private static bool isEditWindowOpen = false;

        public class OrderProductItem
        {
            public Товар Товар { get; set; }
            public int Количество { get; set; }
            public decimal Сумма => (Товар?.Цена_со_скидкой ?? 0) * Количество;
        }

        private ObservableCollection<OrderProductItem> orderProducts = new ObservableCollection<OrderProductItem>();

        public OrderAddEdit()
        {
            InitializeComponent();

            txtName.Text = "Добавление заказа";
            order = new Заказ();
            isAdd = true;
            btnDelete.Visibility = Visibility.Collapsed;

            txtНомерЗаказа.Visibility = Visibility.Collapsed;
            lblOrderNumber.Visibility = Visibility.Collapsed;

            if (User.LastUser != null)
            {
                txtUserFIO.Text = User.LastUser.ФИО;
            }

            LoadComboBoxes();
            LoadProducts();

            dpДатаЗаказа.SelectedDate = DateTime.Today;
            dpДатаДоставки.SelectedDate = DateTime.Today.AddDays(7);

            lvProducts.ItemsSource = orderProducts;
        }

        public OrderAddEdit(Заказ orderToEdit) : this()
        {
            if (orderToEdit != null)
            {
                if (isEditWindowOpen)
                {
                    MessageBox.Show("Окно редактирования уже открыто. Закройте его перед открытием нового.",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    this.Close();
                    return;
                }

                order = orderToEdit;
                LoadOrderData();
                txtName.Text = "Редактирование заказа";
                isAdd = false;
                btnDelete.Visibility = Visibility.Visible;
                isEditWindowOpen = true;

                txtНомерЗаказа.Visibility = Visibility.Visible;
                lblOrderNumber.Visibility = Visibility.Visible;
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                var pickupPoints = DB.Context.ПунктВыдачи.ToList();
                cmbАдресПунктаВыдачи.ItemsSource = pickupPoints;
                cmbАдресПунктаВыдачи.DisplayMemberPath = "Адрес";
                cmbАдресПунктаВыдачи.SelectedValuePath = "Код";

                var clients = DB.Context.Пользователь
                    .Where(u => u.Роль == "Авторизированный клиент")
                    .ToList();
                cmbКлиент.ItemsSource = clients;
                cmbКлиент.DisplayMemberPath = "ФИО";
                cmbКлиент.SelectedValuePath = "Код";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списков: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                var products = DB.Context.Товар.ToList();
                cmbТовар.ItemsSource = products;

                if (products.Count == 0)
                {
                    MessageBox.Show("В базе данных нет товаров для добавления в заказ",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOrderData()
        {
            try
            {
                txtНомерЗаказа.Text = order.НомерЗаказа.ToString();

                foreach (var item in cmbСтатус.Items)
                {
                    if ((item as System.Windows.Controls.ComboBoxItem)?.Content.ToString() == order.СтатусЗаказа)
                    {
                        cmbСтатус.SelectedItem = item;
                        break;
                    }
                }

                if (order.АдресПунктаВыдачи > 0)
                    cmbАдресПунктаВыдачи.SelectedValue = order.АдресПунктаВыдачи;

                dpДатаЗаказа.SelectedDate = order.ДатаЗаказа;
                dpДатаДоставки.SelectedDate = order.ДатаДоставки;

                if (order.КодКлиента > 0)
                    cmbКлиент.SelectedValue = order.КодКлиента;

                txtКодДляПолучения.Text = order.КодДляПолучения.ToString();

                var orderProductsFromDb = DB.Context.ЗаказТовар
                    .Where(ot => ot.КодЗаказа == order.Код)
                    .ToList();

                foreach (var orderProduct in orderProductsFromDb)
                {
                    var product = DB.Context.Товар.FirstOrDefault(p => p.Код == orderProduct.КодТовара);
                    if (product != null)
                    {
                        orderProducts.Add(new OrderProductItem
                        {
                            Товар = product,
                            Количество = orderProduct.КоличествоТовара
                        });
                    }
                }

                lvProducts.Items.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных заказа: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbТовар.SelectedItem == null)
                {
                    MessageBox.Show("Выберите товар из списка", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(txtКоличествоТовара.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Введите корректное количество (больше 0)", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Товар selectedProduct = cmbТовар.SelectedItem as Товар;

                var existing = orderProducts.FirstOrDefault(op => op.Товар.Код == selectedProduct.Код);
                if (existing != null)
                {
                    existing.Количество += quantity;
                    MessageBox.Show($"Количество товара \"{selectedProduct.НаименованиеТовара}\" увеличено до {existing.Количество}",
                        "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    orderProducts.Add(new OrderProductItem
                    {
                        Товар = selectedProduct,
                        Количество = quantity
                    });
                    MessageBox.Show($"Товар \"{selectedProduct.НаименованиеТовара}\" добавлен в заказ",
                        "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                lvProducts.Items.Refresh();

                cmbТовар.SelectedIndex = -1;
                txtКоличествоТовара.Text = "1";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении товара: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnRemoveProduct_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            OrderProductItem productToRemove = button?.Tag as OrderProductItem;

            if (productToRemove != null)
            {
                var result = MessageBox.Show($"Удалить товар \"{productToRemove.Товар.НаименованиеТовара}\" из заказа?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    orderProducts.Remove(productToRemove);
                    lvProducts.Items.Refresh();
                }
            }
        }

        private bool ValidateOrder()
        {
            if (cmbСтатус.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (cmbАдресПунктаВыдачи.SelectedItem == null)
            {
                MessageBox.Show("Выберите адрес пункта выдачи", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!dpДатаЗаказа.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату заказа", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!dpДатаДоставки.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату доставки", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (dpДатаДоставки.SelectedDate < dpДатаЗаказа.SelectedDate)
            {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (cmbКлиент.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!int.TryParse(txtКодДляПолучения.Text, out int code) || code < 100 || code > 999999)
            {
                MessageBox.Show("Введите корректный код для получения (6-значное число)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (orderProducts.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в заказ", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        private string GenerateOrderArticles()
        {
            List<string> articles = new List<string>();
            foreach (var item in orderProducts)
            {
                articles.Add(item.Товар.Артикул);
                articles.Add(item.Количество.ToString());
            }
            return string.Join(", ", articles);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateOrder())
                    return;

                if (isAdd)
                {
                    order = new Заказ();
                    int maxCode = DB.Context.Заказ.Any() ? DB.Context.Заказ.Max(o => o.Код) : 0;
                    order.Код = maxCode + 1;

                    int maxOrderNumber = DB.Context.Заказ.Any() ? DB.Context.Заказ.Max(o => o.НомерЗаказа) : 0;
                    order.НомерЗаказа = maxOrderNumber + 1;

                    DB.Context.Заказ.Add(order);
                }
                else
                {
                    var oldOrderProducts = DB.Context.ЗаказТовар.Where(ot => ot.КодЗаказа == order.Код).ToList();
                    DB.Context.ЗаказТовар.RemoveRange(oldOrderProducts);
                }

                order.АртикулЗаказа = GenerateOrderArticles();
                order.СтатусЗаказа = (cmbСтатус.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();
                order.АдресПунктаВыдачи = (int)cmbАдресПунктаВыдачи.SelectedValue;
                order.ДатаЗаказа = dpДатаЗаказа.SelectedDate.Value;
                order.ДатаДоставки = dpДатаДоставки.SelectedDate.Value;
                order.КодКлиента = (int)cmbКлиент.SelectedValue;
                order.КодДляПолучения = int.Parse(txtКодДляПолучения.Text);

                DB.Context.SaveChanges();

                int maxOrderProductCode = DB.Context.ЗаказТовар.Any() ? DB.Context.ЗаказТовар.Max(ot => ot.Код) : 0;

                foreach (var item in orderProducts)
                {
                    maxOrderProductCode++;
                    var orderProduct = new ЗаказТовар
                    {
                        Код = maxOrderProductCode,
                        КодЗаказа = order.Код,
                        КодТовара = item.Товар.Код,
                        КоличествоТовара = item.Количество
                    };
                    DB.Context.ЗаказТовар.Add(orderProduct);
                }

                DB.Context.SaveChanges();

                MessageBox.Show("Сохранено успешно", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdd && order != null)
            {
                var result = MessageBox.Show($"Вы действительно хотите удалить заказ №{order.НомерЗаказа}?\nВсе товары в заказе также будут удалены.",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var orderProductsToDelete = DB.Context.ЗаказТовар.Where(ot => ot.КодЗаказа == order.Код).ToList();
                        DB.Context.ЗаказТовар.RemoveRange(orderProductsToDelete);
                        DB.Context.Заказ.Remove(order);
                        DB.Context.SaveChanges();

                        MessageBox.Show("Заказ удален успешно", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!isAdd)
                isEditWindowOpen = false;
        }
    }
}