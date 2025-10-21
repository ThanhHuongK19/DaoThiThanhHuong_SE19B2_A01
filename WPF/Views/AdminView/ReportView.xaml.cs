using System.Windows.Controls;
namespace DaoThiThanhHuongWPF.Views.AdminView
{
    public partial class ReportView : UserControl
    {
        public ReportView()
        {
            InitializeComponent();
            DataContext = new ViewModels.ReportViewModel();
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }
    }
}