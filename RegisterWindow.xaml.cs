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

namespace TypicalProject
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        TypicalDBEntities db = new TypicalDBEntities();
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (first_name.Text != "" && second_name.Text != "" && login.Text != "" && password.Text != "")
            {
                if (login.Text.Length < 5 || password.Text.Length < 5)
                {
                    MessageBox.Show("логин или пароль слишком короткий, сделай длинее");
                }
                else
                {
                    if (password.Text != passwordconfirm.Text)
                    {
                        MessageBox.Show("пароли не совпадают");
                    }
                    else
                    {
                        var user = new users
                        {
                            first_name = first_name.Text,
                            second_name = second_name.Text,
                            last_name = last_name.Text,
                            login = login.Text,
                            password = password.Text,
                            type = 1
                        };
                        db.users.Add(user);
                        db.SaveChanges();
                        MessageBox.Show("регистрация успешна");
                        MainWindow window = new MainWindow();
                        window.Show();
                        this.Close();
                    }
                }
            }
        }

        private void second_name_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Key < Key.A || e.Key > Key.Z) && e.Key != Key.Back && e.Key != Key.Left && e.Key != Key.Right && e.Key != Key.Tab)
            {
                e.Handled = true;
            }
        }

        private void first_name_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Key < Key.A || e.Key > Key.Z) && e.Key != Key.Back && e.Key != Key.Left && e.Key != Key.Right && e.Key != Key.Tab)
            {
                e.Handled = true;
            }
        }

        private void last_name_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Key < Key.A || e.Key > Key.Z) && e.Key != Key.Back && e.Key != Key.Left && e.Key != Key.Right && e.Key != Key.Tab)
            {
                e.Handled = true;
            }
        }
    }
}
