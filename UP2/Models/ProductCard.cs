using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media.Imaging;

namespace UP2
{
    public class ProductCard
    {
        private static readonly CultureInfo RussianCulture = new CultureInfo("ru-RU");

        public int ProductId { get; set; }

        public string Article { get; set; }

        public string ProductName { get; set; }

        public string CategoryName { get; set; }

        public string Description { get; set; }

        public string ManufacturerName { get; set; }

        public string SupplierName { get; set; }

        public string UnitName { get; set; }

        public decimal Price { get; set; }

        public decimal DiscountPercent { get; set; }

        public int StockQuantity { get; set; }

        public BitmapImage Photo { get; set; }
        public Visibility AdminButtonVisibility => Session.CanEdit
    ? Visibility.Visible
    : Visibility.Collapsed;

        public string Title => CategoryName + " | " + ProductName;

        public bool HasDiscount => DiscountPercent > 0;

        public bool HasHighDiscount => DiscountPercent > 15;

        public bool IsOutOfStock => StockQuantity <= 0;

        public decimal FinalPrice => Math.Round(Price * (100 - DiscountPercent) / 100, 2);

        public string PriceText => Price.ToString("N2", RussianCulture) + " руб.";

        public string FinalPriceText => FinalPrice.ToString("N2", RussianCulture) + " руб.";

        public string DiscountText => DiscountPercent.ToString("0.##", RussianCulture) + "%";
    }
}