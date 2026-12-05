using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP2
{
    public partial class OrdersPage : Page
    {
        private List<OrderCard> orders = new List<OrderCard>();

        public OrdersPage()
        {
            InitializeComponent();
            UserNameTextBlock.Text = Session.FullName;

            // Добавлять, редактировать и удалять заказы может только администратор
            AddOrderButton.Visibility = Session.CanEdit
                ? Visibility.Visible
                : Visibility.Collapsed;

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (var context = new VeloDriveDBEntities())
                {
                    var rows = context.Orders
                        .OrderBy(o => o.OrderId)
                        .Select(o => new
                        {
                            o.OrderId,
                            o.OrderDate,
                            o.DeliveryDate,
                            StatusName = o.OrderStatuses.OrderStatusName,
                            Address = o.PickupPoints.Address,
                            Items = o.OrderItems
                                .OrderBy(i => i.ProductId)
                                .Select(i => new { i.Products.Article, i.Quantity })
                        })
                        .ToList();

                    orders = rows
                        .Select(row => new OrderCard
                        {
                            OrderId = row.OrderId,
                            OrderDate = row.OrderDate,
                            DeliveryDate = row.DeliveryDate,
                            StatusName = row.StatusName,
                            Address = row.Address,
                            Composition = string.Join(
                                ", ",
                                row.Items.Select(i => i.Article + ", " + i.Quantity))
                        })
                        .ToList();
                }

                OrdersListBox.ItemsSource = orders;
                EmptyTextBlock.Visibility = orders.Count == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить список заказов из базы данных. Проверьте, что SQL Server запущен, и откройте список заново.",
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // orderId = null означает добавление нового заказа
        private void OpenEditor(int? orderId)
        {
            var window = new OrderEditWindow(orderId);

            if (!window.CanOpen)
            {
                return;
            }

            window.Owner = Window.GetWindow(this);

            // Окно модальное, поэтому вторую форму одновременно открыть нельзя
            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        private void OrdersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var card = OrdersListBox.SelectedItem as OrderCard;

            if (card == null)
            {
                return;
            }

            // Сбрасываем выделение, чтобы тот же заказ можно было открыть повторно
            OrdersListBox.SelectedItem = null;

            if (Session.CanEdit)
            {
                OpenEditor(card.OrderId);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            int orderId = (int)((Button)sender).Tag;

            MessageBoxResult answer = MessageBox.Show(
                "Удалить заказ №" + orderId + " вместе с его составом? Это действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (var context = new VeloDriveDBEntities())
                {
                    Orders order = context.Orders.Find(orderId);

                    if (order != null)
                    {
                        // Состав заказа база удаляет сама (каскадное удаление)
                        context.Orders.Remove(order);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Не удалось удалить заказ. Проверьте, что SQL Server запущен, и повторите попытку.",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            LoadOrders();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                NavigationService.Navigate(new ProductsPage());
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignOut();
            NavigationService.Navigate(new LoginPage());
        }
    }
}