using Microsoft.Win32;
using Podgotovka.Classes;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Podgotovka.Windows
{
    public partial class ProductAddEdit : Window
    {
        private bool isAdd = false;
        private Товар product;
        private string selectedImagePath = null;
        private static bool isEditWindowOpen = false;

        public ProductAddEdit()
        {
            InitializeComponent();

            txtName.Text = "Добавление товара";
            product = new Товар();
            isAdd = true;
            btnDelete.Visibility = Visibility.Collapsed;

            if (User.LastUser != null)
            {
                txtUserFIO.Text = User.LastUser.ФИО;
            }

            txtКод.Visibility = Visibility.Collapsed;
            lblCode.Visibility = Visibility.Collapsed;
        }

        public ProductAddEdit(Товар productToEdit) : this()
        {
            if (productToEdit != null)
            {
                if (isEditWindowOpen)
                {
                    MessageBox.Show("Окно редактирования уже открыто. Закройте его перед открытием нового.",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    this.Close();
                    return;
                }

                product = productToEdit;
                LoadProductData();
                txtName.Text = "Редактирование товара";
                isAdd = false;
                btnDelete.Visibility = Visibility.Visible;
                isEditWindowOpen = true;

                txtКод.Visibility = Visibility.Visible;
                lblCode.Visibility = Visibility.Visible;
            }
        }

        private void LoadProductData()
        {
            txtКод.Text = product.Код.ToString();
            txtАртикул.Text = product.Артикул;
            txtНаименование.Text = product.НаименованиеТовара;
            cmbКатегория.Text = product.КатегорияТовара;
            txtОписание.Text = product.ОписаниеТовара;
            cmbПроизводитель.Text = product.Производитель;
            txtПоставщик.Text = product.Поставщик;
            txtЦена.Text = product.Цена.ToString("F2");
            txtЕдиницаИзмерения.Text = product.ЕдиницаИзмерения;
            txtКоличество.Text = product.КоличествоНаСкладе.ToString();
            txtСкидка.Text = product.ДействующаяСкидка.ToString();

            if (!string.IsNullOrEmpty(product.Фото) && File.Exists(product.Фото))
            {
                selectedImagePath = product.Фото;
                txtPhotoPath.Text = Path.GetFileName(product.Фото);
                LoadImageToPreview(product.Фото);
            }
        }

        private void LoadImageToPreview(string imagePath)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                bitmap.EndInit();
                imgPreview.Source = bitmap;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void btnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            openFileDialog.Title = "Выберите фото товара";

            if (openFileDialog.ShowDialog() == true)
            {
                selectedImagePath = openFileDialog.FileName;
                txtPhotoPath.Text = Path.GetFileName(selectedImagePath);
                LoadImageToPreview(selectedImagePath);
            }
        }

        private string SaveImage(string sourcePath, int productCode)
        {
            if (string.IsNullOrEmpty(sourcePath))
                return null;

            try
            {
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string imagesDirectory = Path.Combine(appDirectory, "Images");

                if (!Directory.Exists(imagesDirectory))
                    Directory.CreateDirectory(imagesDirectory);

                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                string fileName = $"{productCode}_{timestamp}.jpg";
                string targetPath = Path.Combine(imagesDirectory, fileName);

                File.Copy(sourcePath, targetPath, true);

                return targetPath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtАртикул.Text))
                {
                    MessageBox.Show("Заполните поле Артикул", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtНаименование.Text))
                {
                    MessageBox.Show("Заполните поле Наименование товара", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!decimal.TryParse(txtЦена.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Введите корректную цену (неотрицательное число)", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(txtКоличество.Text, out int stock) || stock < 0)
                {
                    MessageBox.Show("Введите корректное количество (неотрицательное число)", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(txtСкидка.Text, out int discount) || discount < 0 || discount > 100)
                {
                    MessageBox.Show("Введите корректную скидку (от 0 до 100)", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtЕдиницаИзмерения.Text))
                {
                    MessageBox.Show("Заполните поле Единица измерения", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var existingProduct = DB.Context.Товар
                    .FirstOrDefault(p => p.Артикул == txtАртикул.Text.Trim() &&
                                        (isAdd || p.Код != product.Код));

                if (existingProduct != null)
                {
                    MessageBox.Show("Товар с таким артикулом уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (isAdd)
                {
                    product = new Товар();
                    int maxCode = DB.Context.Товар.Any() ? DB.Context.Товар.Max(p => p.Код) : 0;
                    product.Код = maxCode + 1;
                    DB.Context.Товар.Add(product);
                }
                else
                {
                    string oldImagePath = product.Фото;
                    if (!string.IsNullOrEmpty(oldImagePath) && File.Exists(oldImagePath))
                    {
                        try
                        {
                            File.Delete(oldImagePath);
                        }
                        catch { }
                    }
                }

                product.Артикул = txtАртикул.Text.Trim();
                product.НаименованиеТовара = txtНаименование.Text.Trim();
                product.КатегорияТовара = cmbКатегория.Text.Trim();
                product.ОписаниеТовара = txtОписание.Text.Trim();
                product.Производитель = cmbПроизводитель.Text.Trim();
                product.Поставщик = txtПоставщик.Text.Trim();
                product.Цена = price;
                product.ЕдиницаИзмерения = txtЕдиницаИзмерения.Text.Trim();
                product.КоличествоНаСкладе = stock;
                product.ДействующаяСкидка = discount;

                if (!string.IsNullOrEmpty(selectedImagePath))
                {
                    string newImagePath = SaveImage(selectedImagePath, product.Код);
                    product.Фото = newImagePath;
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
            if (!isAdd && product != null)
            {
                bool isUsedInOrders = DB.Context.ЗаказТовар.Any(ot => ot.КодТовара == product.Код);

                if (isUsedInOrders)
                {
                    MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах.",
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = MessageBox.Show($"Вы действительно хотите удалить товар \"{product.НаименованиеТовара}\"?\nЭто действие необратимо.",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        string imageToDelete = product.Фото;

                        DB.Context.Товар.Remove(product);
                        DB.Context.SaveChanges();

                        if (!string.IsNullOrEmpty(imageToDelete) && File.Exists(imageToDelete))
                        {
                            try
                            {
                                File.Delete(imageToDelete);
                            }
                            catch { }
                        }

                        MessageBox.Show("Товар удален успешно", "Успех",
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