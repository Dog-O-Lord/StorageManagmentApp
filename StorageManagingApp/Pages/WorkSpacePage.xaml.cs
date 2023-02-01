using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StorageManagingApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для WorkSpacePage.xaml
    /// </summary>
    public partial class WorkSpacePage : Page
    {
        public WorkSpacePage()
        {
            InitializeComponent();
        }

        private void WarehouseContentBtn_Click(object sender, RoutedEventArgs e)
        {
            WorkFrame.Navigate(new WarehouseContentPage());
        }
        private void OrderListBtn_Click(object sender, RoutedEventArgs e)
        {
            WorkFrame.Navigate(new OrderPage());
        }

        private void EmployeeListBtn_Click(object sender, RoutedEventArgs e)
        {
            WorkFrame.Navigate(new EmployeeListPage());
        }
    }
}
