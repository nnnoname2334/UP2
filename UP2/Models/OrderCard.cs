using System;
using System.Globalization;
using System.Windows;

namespace UP2
{
    public class OrderCard
    {
        private static readonly CultureInfo RussianCulture = new CultureInfo("ru-RU");

        public int OrderId { get; set; }

        // Состав заказа в виде «артикул, количество, артикул, количество»
        public string Composition { get; set; }

        public string StatusName { get; set; }

        public string Address { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public string StatusText => "Статус заказа: " + StatusName;

        public string AddressText => "Адрес пункта выдачи: " + Address;

        public string OrderDateText => "Дата заказа: " + OrderDate.ToString("dd.MM.yyyy", RussianCulture);

        public string DeliveryDateText => DeliveryDate.HasValue
            ? DeliveryDate.Value.ToString("dd.MM.yyyy", RussianCulture)
            : "не указана";

        public Visibility AdminButtonVisibility => Session.CanEdit
            ? Visibility.Visible
            : Visibility.Collapsed;
    }
}