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
using System.Windows.Shapes;

namespace SMTP
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public string LoginUser { get; set; }
        public string PasswordUser { get; set; }
        public Login()
        {
            InitializeComponent();
        }
        public Login(string Login,string Password)
        {
            InitializeComponent();
            LoginUser = Login;
            PasswordUser = Password;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
