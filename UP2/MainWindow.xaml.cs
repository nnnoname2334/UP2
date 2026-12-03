using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace UP2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is Page page)
            {
                Title = "ВелосипедДрайв — " + page.Title;
            }

            // После выхода на окно входа очищаем историю переходов
            if (e.Content is LoginPage)
            {
                while (MainFrame.CanGoBack)
                {
                    MainFrame.RemoveBackEntry();
                }
            }
        }
    }
}