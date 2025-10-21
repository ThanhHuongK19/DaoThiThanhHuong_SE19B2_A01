using System.Windows.Controls;
using DaoThiThanhHuongWPF.ViewModels;

namespace DaoThiThanhHuongWPF.Views.AdminView
{

    public partial class CustomersView : UserControl
    {
        public CustomersView()
        {
            InitializeComponent();
            DataContext = new CustomersViewModel();
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, System.Windows.RoutedEventArgs e)
        {

        }
    }
}