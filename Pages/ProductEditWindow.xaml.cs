using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Bike_Demka.Pages
{
    public partial class ProductEditWindow : Window
    {
        private readonly Product editingProduct;
        private string selectedImagePath;

        public ProductEditWindow(Product product = null)
        {
            InitializeComponent();

            // Сохраняем товар, который передан для редактирования.
            // Если товар не передан, окно будет использоваться для добавления.
            editingProduct = product;

            CategoryBox.ItemsSource = Core.Context.Category.ToList();
            ManufacturerBox.ItemsSource = Core.Context.Manufacturer.ToList();
            ProviderBox.ItemsSource = Core.Context.Provider.ToList();

            if (editingProduct != null)
            {
                WindowTitle.Text = "Редактирование товара";
                LoadProduct();
            }
            else
            {
                SaleBox.Text = "0";
                CountBox.Text = "0";
                ShowPlaceholder();
            }
        }

        private void LoadProduct()
        {
            NameBox.Text = editingProduct.Name;
            DescriptionBox.Text = editingProduct.Description;
            CostBox.Text = editingProduct.Cost.ToString(CultureInfo.CurrentCulture);
            EdBox.Text = editingProduct.Ed;
            CountBox.Text = editingProduct.Count.ToString();
            SaleBox.Text = editingProduct.Sale.ToString();

            CategoryBox.SelectedValue = editingProduct.CategoryID;
            ManufacturerBox.SelectedValue = editingProduct.ManufacturerID;
            ProviderBox.SelectedValue = editingProduct.ProviderID;

            ShowProductImage(editingProduct.Photo);
        }

        private void ShowPlaceholder()
        {
            // Показываем стандартное изображение, если фотография товара отсутствует.
            ProductImage.Source = new BitmapImage(
                new Uri("/images/picture.png", UriKind.Relative));
        }

        private void ShowProductImage(string photo)
        {
            // Если путь к фотографии не указан, показываем изображение-заглушку.
            if (string.IsNullOrWhiteSpace(photo))
            {
                ShowPlaceholder();
                return;
            }

            // Получаем имя файла и формируем полный путь к папке с изображениями.
            string fileName = System.IO.Path.GetFileName(photo);
            string path = System.IO.Path.Combine(GetImagesFolder(), fileName);

            if (File.Exists(path))
            {
                // Загружаем изображение из файла.
                // OnLoad позволяет освободить файл после загрузки, чтобы его можно было удалить или заменить.
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.UriSource = new Uri(path, UriKind.Absolute);
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
                ProductImage.Source = image;
            }
            else
                ShowPlaceholder();
        }

        private string GetImagesFolder()
        {
            // Получаем путь к папке images рядом с исполняемым файлом
            // и создаём её, если она ещё не существует.
            string folder = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "images");
            Directory.CreateDirectory(folder);
            return folder;
        }

        private void ChooseImage_Click(object sender, RoutedEventArgs e)
        {
            // Открываем диалог выбора фотографии с компьютера.
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите фотографию товара",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                // Запоминаем путь к выбранному файлу и показываем его в окне.
                selectedImagePath = dialog.FileName;
                ProductImage.Source = new BitmapImage(new Uri(selectedImagePath));
            }
        }

        private string SaveResizedImage(string sourcePath)
        {
            string imagesFolder = GetImagesFolder();

            // Загружаем выбранную фотографию в память.
            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(sourcePath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();

            // Уменьшаем изображение, если оно превышает размеры 300x200.
            // Пропорции фотографии при этом сохраняются.
            double scale = Math.Min(1, Math.Min(300.0 / bitmap.PixelWidth, 200.0 / bitmap.PixelHeight));
            TransformedBitmap resized = new TransformedBitmap(bitmap, new ScaleTransform(scale, scale));

            // Создаём уникальное имя файла, чтобы фотографии не перезаписывали друг друга.
            string fileName = Guid.NewGuid().ToString("N") + ".jpg";
            string fullPath = System.IO.Path.Combine(imagesFolder, fileName);

            // Сохраняем уменьшенную фотографию в формате JPEG с качеством 85%.
            JpegBitmapEncoder encoder = new JpegBitmapEncoder();
            encoder.QualityLevel = 85;
            encoder.Frames.Add(BitmapFrame.Create(resized));

            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
                encoder.Save(stream);

            // Проверяем, что файл действительно появился после сохранения.
            if (!File.Exists(fullPath))
                throw new Exception("Фотография не была сохранена!");

            // Возвращаем относительный путь, который будет записан в базу данных.
            return "images/" + fileName;
        }

        private void DeleteOldImage(string photoPath)
        {
            // Если путь не указан, удалять нечего.
            if (string.IsNullOrWhiteSpace(photoPath))
                return;

            string fileName = System.IO.Path.GetFileName(photoPath);

            // Не удаляем стандартную фотографию-заглушку.
            if (fileName.Equals("picture.png", StringComparison.OrdinalIgnoreCase))
                return;

            string imagesFolder = GetImagesFolder();
            string fullPath = System.IO.Path.Combine(imagesFolder, fileName);

            // Удаляем файл, только если он существует.
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user == null || Core.user.Role != 1)
            {
                MessageBox.Show("Сохранять товары может только администратор!");
                return;
            }

            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(EdBox.Text) ||
                CategoryBox.SelectedValue == null ||
                ManufacturerBox.SelectedValue == null ||
                ProviderBox.SelectedValue == null ||
                string.IsNullOrWhiteSpace(CostBox.Text) ||
                string.IsNullOrWhiteSpace(CountBox.Text) ||
                string.IsNullOrWhiteSpace(SaleBox.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!");
                return;
            }

            string costText = CostBox.Text.Trim().Replace(',', '.');

            if (!double.TryParse(costText, NumberStyles.Number,
                CultureInfo.InvariantCulture, out double cost) || cost < 0)
            {
                MessageBox.Show("Введите корректную цену!");
                return;
            }

            if (!int.TryParse(CountBox.Text, out int count) || count < 0)
            {
                MessageBox.Show("Количество не может быть отрицательным!");
                return;
            }

            if (!int.TryParse(SaleBox.Text, out int sale) || sale < 0 || sale > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100!");
                return;
            }

            // Запоминаем пути к новой и старой фотографиям.
            // Это понадобится, чтобы удалить старый файл после успешного сохранения
            // или убрать новый файл, если сохранение завершится ошибкой.
            string newImagePath = null;
            string oldImagePath = editingProduct?.Photo;

            try
            {
                Product product;

                if (editingProduct == null)
                {
                    product = new Product();
                    Core.Context.Product.Add(product);
                }
                else
                {
                    product = editingProduct;
                }

                product.Name = NameBox.Text.Trim();
                product.Description = DescriptionBox.Text.Trim();
                product.Cost = cost;
                product.Ed = EdBox.Text.Trim();
                product.Count = count;
                product.Sale = sale;
                product.CategoryID = (int)CategoryBox.SelectedValue;
                product.ManufacturerID = (int)ManufacturerBox.SelectedValue;
                product.ProviderID = (int)ProviderBox.SelectedValue;

                // Если пользователь выбрал новую фотографию, уменьшаем её и сохраняем.
                if (!string.IsNullOrWhiteSpace(selectedImagePath))
                {
                    newImagePath = SaveResizedImage(selectedImagePath);
                    product.Photo = newImagePath;
                }

                Core.Context.SaveChanges();

                // Старую фотографию удаляем только после успешного сохранения новой.
                if (newImagePath != null && !string.IsNullOrWhiteSpace(oldImagePath))
                {
                    DeleteOldImage(oldImagePath);
                }

                MessageBox.Show("Данные товара успешно сохранены!");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                
                if (newImagePath != null)
                    DeleteOldImage(newImagePath);

                MessageBox.Show("Ошибка при сохранении товара: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}