using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using Microsoft.Win32;

namespace UP2
{
    public partial class ProductEditWindow : Window
    {
        private static readonly CultureInfo RussianCulture = new CultureInfo("ru-RU");

        private readonly int? productId;
        private string currentPhotoPath;
        private string selectedFilePath;

        public bool CanOpen { get; private set; } = true;

        // productId = null: добавление нового товара, иначе редактирование существующего
        public ProductEditWindow(int? productId)
        {
            InitializeComponent();
            this.productId = productId;

            try
            {
                LoadLookups();

                if (productId.HasValue)
                {
                    HeaderTextBlock.Text = "Редактирование товара";
                    Title = "Редактирование товара";
                    LoadProduct(productId.Value);
                }
                else
                {
                    HeaderTextBlock.Text = "Добавление товара";
                    Title = "Добавление товара";

                    // ID при добавлении не показываем: его выдаёт база (предыдущий + 1)
                    IdPanel.Visibility = Visibility.Collapsed;
                    StockTextBox.Text = "0";
                    DiscountTextBox.Text = "0";
                    PhotoImage.Source = ImageHelper.Load(null);
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить данные для формы из базы данных. Проверьте, что SQL Server запущен, и откройте форму заново.",
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                CanOpen = false;
            }
        }

        private void LoadLookups()
        {
            using (var context = new VeloDriveDBEntities())
            {
                CategoryComboBox.ItemsSource = context.Categories.OrderBy(c => c.CategoryName).ToList();
                ManufacturerComboBox.ItemsSource = context.Manufacturers.OrderBy(m => m.ManufacturerName).ToList();
                SupplierComboBox.ItemsSource = context.Suppliers.OrderBy(s => s.SupplierName).ToList();
                UnitComboBox.ItemsSource = context.Units.OrderBy(u => u.UnitName).ToList();
            }
        }

        private void LoadProduct(int id)
        {
            using (var context = new VeloDriveDBEntities())
            {
                Products product = context.Products.Find(id);

                if (product == null)
                {
                    MessageBox.Show(
                        "Товар не найден: возможно, его уже удалили. Закройте форму и обновите список товаров.",
                        "Товар не найден",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    CanOpen = false;
                    return;
                }

                IdTextBox.Text = product.ProductId.ToString();
                ArticleTextBox.Text = product.Article;
                ProductNameTextBox.Text = product.ProductName;
                CategoryComboBox.SelectedValue = product.CategoryId;
                DescriptionTextBox.Text = product.Description;
                ManufacturerComboBox.SelectedValue = product.ManufacturerId;
                SupplierComboBox.SelectedValue = product.SupplierId;
                UnitComboBox.SelectedValue = product.UnitId;
                PriceTextBox.Text = product.Price.ToString("0.00", RussianCulture);
                StockTextBox.Text = product.StockQuantity.ToString();
                DiscountTextBox.Text = product.DiscountPercent.ToString("0.##", RussianCulture);

                currentPhotoPath = product.PhotoPath;
                PhotoImage.Source = ImageHelper.Load(currentPhotoPath);
            }
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выбор фото товара",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            try
            {
                PhotoImage.Source = ImageHelper.LoadFromFile(dialog.FileName);
                selectedFilePath = dialog.FileName;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Не удалось открыть выбранный файл как изображение. Выберите файл в формате JPG, PNG или BMP.",
                    "Ошибка файла",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private static bool TryParseDecimal(string text, out decimal value)
        {
            string normalized = (text ?? string.Empty).Trim().Replace('.', ',');
            return decimal.TryParse(normalized, NumberStyles.Number, RussianCulture, out value);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var errors = new List<string>();

            string article = ArticleTextBox.Text.Trim();
            string name = ProductNameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();

            if (article.Length == 0)
            {
                errors.Add("Артикул: введите артикул товара.");
            }

            if (name.Length == 0)
            {
                errors.Add("Наименование: введите наименование товара.");
            }

            if (CategoryComboBox.SelectedValue == null)
            {
                errors.Add("Категория: выберите категорию из списка.");
            }

            if (ManufacturerComboBox.SelectedValue == null)
            {
                errors.Add("Производитель: выберите производителя из списка.");
            }

            if (SupplierComboBox.SelectedValue == null)
            {
                errors.Add("Поставщик: выберите поставщика из списка.");
            }

            if (UnitComboBox.SelectedValue == null)
            {
                errors.Add("Единица измерения: выберите значение из списка.");
            }

            decimal price;
            if (!TryParseDecimal(PriceTextBox.Text, out price))
            {
                errors.Add("Цена: введите число, например 1250,50.");
            }
            else if (price < 0)
            {
                errors.Add("Цена: значение не может быть отрицательным.");
            }
            else if (decimal.Round(price, 2) != price)
            {
                errors.Add("Цена: допускается не более двух знаков после запятой.");
            }
            else if (price > 99999999.99m)
            {
                errors.Add("Цена: слишком большое значение.");
            }

            int stock;
            if (!int.TryParse(StockTextBox.Text.Trim(), out stock))
            {
                errors.Add("Количество на складе: введите целое число, например 15.");
            }
            else if (stock < 0)
            {
                errors.Add("Количество на складе: значение не может быть отрицательным.");
            }

            decimal discount;
            if (!TryParseDecimal(DiscountTextBox.Text, out discount))
            {
                errors.Add("Скидка: введите число от 0 до 100, например 15.");
            }
            else if (discount < 0 || discount > 100)
            {
                errors.Add("Скидка: значение должно быть от 0 до 100.");
            }
            else if (decimal.Round(discount, 2) != discount)
            {
                errors.Add("Скидка: допускается не более двух знаков после запятой.");
            }

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    "Исправьте ошибки и нажмите «Сохранить» ещё раз:\n\n• " + string.Join("\n• ", errors),
                    "Проверьте введённые данные",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string newPhotoPath = null;

            try
            {
                using (var context = new VeloDriveDBEntities())
                {
                    int currentId = productId ?? 0;

                    if (context.Products.Any(p => p.Article == article && p.ProductId != currentId))
                    {
                        MessageBox.Show(
                            "Товар с артикулом «" + article + "» уже есть в базе. Укажите другой артикул.",
                            "Артикул уже используется",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    Products product;

                    if (productId.HasValue)
                    {
                        product = context.Products.Find(productId.Value);

                        if (product == null)
                        {
                            MessageBox.Show(
                                "Товар не найден: возможно, его уже удалили. Закройте форму и обновите список товаров.",
                                "Товар не найден",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }
                    }
                    else
                    {
                        product = new Products();
                        context.Products.Add(product);
                    }

                    product.Article = article;
                    product.ProductName = name;
                    product.CategoryId = (int)CategoryComboBox.SelectedValue;
                    product.Description = description.Length == 0 ? null : description;
                    product.ManufacturerId = (int)ManufacturerComboBox.SelectedValue;
                    product.SupplierId = (int)SupplierComboBox.SelectedValue;
                    product.UnitId = (int)UnitComboBox.SelectedValue;
                    product.Price = price;
                    product.StockQuantity = stock;
                    product.DiscountPercent = discount;

                    string oldPhotoPath = product.PhotoPath;

                    if (selectedFilePath != null)
                    {
                        newPhotoPath = ImageHelper.SaveResized(selectedFilePath);
                        product.PhotoPath = newPhotoPath;
                    }

                    context.SaveChanges();

                    // Старое фото удаляем только после успешного сохранения и если им не пользуется другой товар
                    if (newPhotoPath != null
                        && !string.IsNullOrEmpty(oldPhotoPath)
                        && !context.Products.Any(p => p.PhotoPath == oldPhotoPath))
                    {
                        ImageHelper.DeletePhoto(oldPhotoPath);
                    }
                }
            }
            catch (Exception)
            {
                // Новый файл фото уже мог записаться на диск: убираем его, чтобы не копились лишние файлы
                ImageHelper.DeletePhoto(newPhotoPath);

                MessageBox.Show(
                    "Не удалось сохранить товар. Проверьте, что SQL Server запущен, и нажмите «Сохранить» ещё раз.",
                    "Ошибка сохранения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
        }
    }
}