using System.Windows;
using XamDataGrid_Field_AllowEdit.ViewModel;

namespace XamDataGrid_Field_AllowEdit
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // ViewModel を Window の DataContext へ割り当て
            MainViewModel vm = new MainViewModel();
            this.DataContext = vm;
        }
    }
}
