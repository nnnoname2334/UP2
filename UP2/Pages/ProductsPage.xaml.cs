using System.Windows;
using System.Windows.Controls;

namespace UP2
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            UserNameTextBlock.Text = Session.FullName;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignOut();
            NavigationService.Navigate(new LoginPage());
        }
    }
}