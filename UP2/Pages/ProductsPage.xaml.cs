using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP2
{
    public partial class ProductsPage : Page
    {
        private const int SortNone = 0;
        private const int SortStockAscending = 1;
        private const int SortStockDescending = 2;
        private const int SortPriceAscending = 3;
        private const int SortPriceDescending = 4;
        private const int SortDiscountAscending = 5;
        private const int SortDiscountDescending = 6;

        private const int DiscountAll = 0;
        private const int DiscountLow = 1;
        private const int DiscountMiddle = 2;
        private const int DiscountHigh = 3;

        private List<ProductCard> allProducts = new List<ProductCard>();
        private bool isReady;

        public ProductsPage()
        {
            InitializeComponent();
            UserNameTextBlock.Text = Session.FullName;

            SortComboBox.ItemsSource = new[]
            {
                "Без сортировки",
                "Остаток: по возрастанию",
                "Остаток: по убыванию",
                "Цена: по возрастанию",
                "Цена: по убыванию",
                "Скидка: по возрастанию",
                "Скидка: по убыванию"
            };
            SortComboBox.SelectedIndex = SortNone;

            DiscountFilterComboBox.ItemsSource = new[]
            {
                "Все диапазоны",
                "0–11,99%",
                "12–18,99%",
                "19% и более"
            };
            DiscountFilterComboBox.SelectedIndex = DiscountAll;

            // Поиск, сортировка и фильтр доступны только менеджеру и администратору
            ControlsPanel.Visibility = Session.CanSearchAndFilter
                ? Visibility.Visible
                : Visibility.Collapsed;

            LoadProducts();
            isReady = true;
            ApplyFilters();
        }

        private void LoadProducts()
        {
            try
            {
                using (var context = new VeloDriveDBEntities())
                {
                    var rows = context.Products
                        .OrderBy(p => p.ProductId)
                        .Select(p => new
                        {
                            p.ProductId,
                            p.Article,
                            p.ProductName,
                            CategoryName = p.Categories.CategoryName,
                            p.Description,
                            ManufacturerName = p.Manufacturers.ManufacturerName,
                            SupplierName = p.Suppliers.SupplierName,
                            UnitName = p.Units.UnitName,
                            p.Price,
                            p.DiscountPercent,
                            p.StockQuantity,
                            p.PhotoPath
                        })
                        .ToList();

                    allProducts = rows
                        .Select(row => new ProductCard
                        {
                            ProductId = row.ProductId,
                            Article = row.Article,
                            ProductName = row.ProductName,
                            CategoryName = row.CategoryName,
                            Description = row.Description,
                            ManufacturerName = row.ManufacturerName,
                            SupplierName = row.SupplierName,
                            UnitName = row.UnitName,
                            Price = row.Price,
                            DiscountPercent = row.DiscountPercent,
                            StockQuantity = row.StockQuantity,
                            Photo = ImageHelper.Load(row.PhotoPath)
                        })
                        .ToList();
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить список товаров из базы данных. Проверьте, что SQL Server запущен, и откройте список заново.",
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Одна точка применения всех параметров: поиск, фильтр и сортировка всегда работают вместе
        private void ApplyFilters()
        {
            if (!isReady)
            {
                return;
            }

            IEnumerable<ProductCard> products = allProducts;

            if (Session.CanSearchAndFilter)
            {
                products = Search(products, SearchTextBox.Text);
                products = FilterByDiscount(products, DiscountFilterComboBox.SelectedIndex);
                products = Sort(products, SortComboBox.SelectedIndex);
            }

            List<ProductCard> result = products.ToList();
            ProductsListBox.ItemsSource = result;

            ResultCountTextBlock.Text = "Найдено товаров: " + result.Count + " из " + allProducts.Count;
            EmptyResultTextBlock.Visibility = result.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Каждое слово запроса должно найтись хотя бы в одном из текстовых полей товара
        private static IEnumerable<ProductCard> Search(IEnumerable<ProductCard> products, string query)
        {
            string[] words = (query ?? string.Empty)
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                string currentWord = word;
                products = products.Where(p => MatchesWord(p, currentWord));
            }

            return products;
        }

        private static bool MatchesWord(ProductCard product, string word)
        {
            return Contains(product.Article, word)
                || Contains(product.ProductName, word)
                || Contains(product.CategoryName, word)
                || Contains(product.Description, word)
                || Contains(product.ManufacturerName, word)
                || Contains(product.SupplierName, word)
                || Contains(product.UnitName, word);
        }

        private static bool Contains(string text, string word)
        {
            return text != null
                && text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static IEnumerable<ProductCard> FilterByDiscount(IEnumerable<ProductCard> products, int range)
        {
            switch (range)
            {
                case DiscountLow:
                    return products.Where(p => p.DiscountPercent < 12);
                case DiscountMiddle:
                    return products.Where(p => p.DiscountPercent >= 12 && p.DiscountPercent < 19);
                case DiscountHigh:
                    return products.Where(p => p.DiscountPercent >= 19);
                default:
                    return products;
            }
        }

        private static IEnumerable<ProductCard> Sort(IEnumerable<ProductCard> products, int sortMode)
        {
            switch (sortMode)
            {
                case SortStockAscending:
                    return products.OrderBy(p => p.StockQuantity);
                case SortStockDescending:
                    return products.OrderByDescending(p => p.StockQuantity);
                case SortPriceAscending:
                    return products.OrderBy(p => p.Price);
                case SortPriceDescending:
                    return products.OrderByDescending(p => p.Price);
                case SortDiscountAscending:
                    return products.OrderBy(p => p.DiscountPercent);
                case SortDiscountDescending:
                    return products.OrderByDescending(p => p.DiscountPercent);
                default:
                    return products;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filters_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignOut();
            NavigationService.Navigate(new LoginPage());
        }
    }
}