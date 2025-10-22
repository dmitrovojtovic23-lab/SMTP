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

namespace SMTP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string UserLogin { get; set; }
        public string UserPassword { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            Login loginWindow = new Login(UserLogin,UserPassword);
            if (loginWindow.ShowDialog() == true)
            {
                //MessageBox.Show(Login);
            }
        }
    }
}