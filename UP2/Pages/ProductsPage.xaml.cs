using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP2
{
    public partial class ProductsPage : Page
    {
        private List<ProductCard> allProducts = new List<ProductCard>();

        public ProductsPage()
        {
            InitializeComponent();
            UserNameTextBlock.Text = Session.FullName;
            LoadProducts();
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

                ProductsListBox.ItemsSource = allProducts;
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

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignOut();
            NavigationService.Navigate(new LoginPage());
        }
    }
}