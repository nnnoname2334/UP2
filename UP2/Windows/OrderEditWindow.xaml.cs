using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace UP2
{
    public partial class OrderEditWindow : Window
    {
        private readonly int? orderId;

        public bool CanOpen { get; private set; } = true;

        // orderId = null: добавление нового заказа, иначе редактирование существующего
        public OrderEditWindow(int? orderId)
        {
            InitializeComponent();
            this.orderId = orderId;

            try
            {
                LoadLookups();

                if (orderId.HasValue)
                {
                    HeaderTextBlock.Text = "Редактирование заказа";
                    Title = "Редактирование заказа";
                    LoadOrder(orderId.Value);
                }
                else
                {
                    HeaderTextBlock.Text = "Добавление заказа";
                    Title = "Добавление заказа";
                    IdPanel.Visibility = Visibility.Collapsed;
                    OrderDatePicker.SelectedDate = DateTime.Today;
                    ReceiveCodeTextBox.Text = GetNextReceiveCode().ToString();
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
                StatusComboBox.ItemsSource = context.OrderStatuses.OrderBy(s => s.OrderStatusName).ToList();
                PickupPointComboBox.ItemsSource = context.PickupPoints.OrderBy(p => p.PickupPointId).ToList();
                ClientComboBox.ItemsSource = context.Users.OrderBy(u => u.FullName).ToList();
            }
        }

        // Код получения для нового заказа: последний + 1
        private static int GetNextReceiveCode()
        {
            using (var context = new VeloDriveDBEntities())
            {
                return context.Orders.Any()
                    ? context.Orders.Max(o => o.ReceiveCode) + 1
                    : 901;
            }
        }

        private void LoadOrder(int id)
        {
            using (var context = new VeloDriveDBEntities())
            {
                Orders order = context.Orders.Find(id);

                if (order == null)
                {
                    MessageBox.Show(
                        "Заказ не найден: возможно, его уже удалили. Закройте форму и обновите список заказов.",
                        "Заказ не найден",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    CanOpen = false;
                    return;
                }

                IdTextBox.Text = order.OrderId.ToString();
                CompositionTextBox.Text = string.Join(
                    ", ",
                    order.OrderItems
                        .OrderBy(i => i.ProductId)
                        .Select(i => i.Products.Article + ", " + i.Quantity));
                StatusComboBox.SelectedValue = order.OrderStatusId;
                PickupPointComboBox.SelectedValue = order.PickupPointId;
                ClientComboBox.SelectedValue = order.UserId;
                OrderDatePicker.SelectedDate = order.OrderDate;
                DeliveryDatePicker.SelectedDate = order.DeliveryDate;
                ReceiveCodeTextBox.Text = order.ReceiveCode.ToString();
            }
        }

        // Разбирает строку «артикул, количество, артикул, количество» в пары ProductId -> Quantity
        private static void ParseComposition(
            string text,
            Dictionary<string, int> productIds,
            Dictionary<int, int> items,
            List<string> errors)
        {
            string composition = (text ?? string.Empty).Trim();
            string[] parts = composition.Split(',').Select(p => p.Trim()).ToArray();

            if (composition.Length == 0 || parts.Length % 2 != 0)
            {
                errors.Add("Артикул заказа: укажите товары в формате «артикул, количество, артикул, количество». Например: А112Т4, 2, G843H5, 1.");
                return;
            }

            for (int i = 0; i < parts.Length; i += 2)
            {
                string article = parts[i];
                int productId;

                if (!productIds.TryGetValue(article, out productId))
                {
                    errors.Add("Артикул «" + article + "» не найден среди товаров. Проверьте написание и раскладку клавиатуры: русские и латинские буквы выглядят одинаково.");
                    continue;
                }

                int quantity;

                if (!int.TryParse(parts[i + 1], out quantity) || quantity <= 0)
                {
                    errors.Add("Количество для «" + article + "» должно быть целым числом больше нуля.");
                    continue;
                }

                if (items.ContainsKey(productId))
                {
                    errors.Add("Артикул «" + article + "» указан дважды. Объедините количество в одну запись.");
                    continue;
                }

                items.Add(productId, quantity);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new VeloDriveDBEntities())
                {
                    var errors = new List<string>();
                    var items = new Dictionary<int, int>();

                    Dictionary<string, int> productIds = context.Products.ToDictionary(
                        p => p.Article,
                        p => p.ProductId,
                        StringComparer.OrdinalIgnoreCase);

                    ParseComposition(CompositionTextBox.Text, productIds, items, errors);

                    if (StatusComboBox.SelectedValue == null)
                    {
                        errors.Add("Статус заказа: выберите статус из списка.");
                    }

                    if (PickupPointComboBox.SelectedValue == null)
                    {
                        errors.Add("Адрес пункта выдачи: выберите адрес из списка.");
                    }

                    if (ClientComboBox.SelectedValue == null)
                    {
                        errors.Add("Клиент: выберите клиента из списка.");
                    }

                    DateTime? orderDate = OrderDatePicker.SelectedDate;
                    DateTime? deliveryDate = DeliveryDatePicker.SelectedDate;

                    if (!orderDate.HasValue)
                    {
                        errors.Add("Дата заказа: укажите дату.");
                    }
                    else if (deliveryDate.HasValue && deliveryDate.Value < orderDate.Value)
                    {
                        errors.Add("Дата выдачи: не может быть раньше даты заказа.");
                    }

                    int receiveCode;

                    if (!int.TryParse(ReceiveCodeTextBox.Text.Trim(), out receiveCode) || receiveCode <= 0)
                    {
                        errors.Add("Код получения: введите целое число больше нуля.");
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

                    Orders order;

                    if (orderId.HasValue)
                    {
                        order = context.Orders.Find(orderId.Value);

                        if (order == null)
                        {
                            MessageBox.Show(
                                "Заказ не найден: возможно, его уже удалили. Закройте форму и обновите список заказов.",
                                "Заказ не найден",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }
                    }
                    else
                    {
                        order = new Orders();
                        context.Orders.Add(order);
                    }

                    order.OrderDate = orderDate.Value.Date;
                    order.DeliveryDate = deliveryDate.HasValue ? deliveryDate.Value.Date : (DateTime?)null;
                    order.OrderStatusId = (int)StatusComboBox.SelectedValue;
                    order.PickupPointId = (int)PickupPointComboBox.SelectedValue;
                    order.UserId = (int)ClientComboBox.SelectedValue;
                    order.ReceiveCode = receiveCode;

                    // Обновляем состав: меняем количество у оставшихся товаров, лишние убираем, новые добавляем
                    foreach (OrderItems existing in order.OrderItems.ToList())
                    {
                        int quantity;

                        if (items.TryGetValue(existing.ProductId, out quantity))
                        {
                            existing.Quantity = quantity;
                        }
                        else
                        {
                            context.OrderItems.Remove(existing);
                        }
                    }

                    foreach (KeyValuePair<int, int> pair in items)
                    {
                        if (!order.OrderItems.Any(i => i.ProductId == pair.Key))
                        {
                            order.OrderItems.Add(new OrderItems
                            {
                                ProductId = pair.Key,
                                Quantity = pair.Value
                            });
                        }
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Не удалось сохранить заказ. Проверьте, что SQL Server запущен, и нажмите «Сохранить» ещё раз.",
                    "Ошибка сохранения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
        }
    }
}