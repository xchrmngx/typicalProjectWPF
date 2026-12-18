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

namespace TypicalProject
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TypicalDBEntities db = new TypicalDBEntities();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void EntryButton_Click(object sender, RoutedEventArgs e)
        {
            var user = db.users.FirstOrDefault(x => x.login == user_box.Text && x.password == password_box.Password);

            if (user != null)
            {
                if (user.type == 1) // default user
                {
                    ShopWindow window = new ShopWindow(user);
                    window.Show();
                    this.Close();
                }
                if (user.type == 2) // admin
                {
                    AdminWindow window = new AdminWindow(user);
                    window.Show();
                    this.Close();
                }
                if (user.type == 3) // seller
                {
                    ShopWindow window = new ShopWindow(user);
                    window.Show();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("неверный логин или пароль");
            }
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow window = new RegisterWindow();
            window.Show();
            this.Close();
        }

        private void passwordVisible_Click(object sender, RoutedEventArgs e)
        {
            if (textpassword_box.Visibility == Visibility.Hidden)
            {
                textpassword_box.Text = password_box.Password;
                password_box.Visibility = Visibility.Hidden;
                textpassword_box.Visibility = Visibility.Visible;
            }
            else if (textpassword_box.Visibility == Visibility.Visible)
            {
                password_box.Password = textpassword_box.Text;
                password_box.Visibility = Visibility.Visible;
                textpassword_box.Visibility = Visibility.Hidden;
            }
            
        }
    }
}
