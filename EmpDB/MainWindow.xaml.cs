using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EmpDB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            mainListBox.ItemsSource = DatabaseControl.GetEmployeesList();
        }

        private void RefreshListButton_Click(object sender, RoutedEventArgs e)
        {
            mainListBox.ItemsSource = null;
            mainListBox.ItemsSource = DatabaseControl.GetEmployeesList();
        }
    }
}