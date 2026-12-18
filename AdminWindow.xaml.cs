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
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        TypicalDBEntities db = new TypicalDBEntities();
        List<users> userList;
        public AdminWindow(users user)
        {
            InitializeComponent();
            Welcome_label.Content = $"Привет, {user.first_name + " " + user.second_name + " " + user.last_name}";

            userList = db.users.ToList();
            datagrid.ItemsSource = userList;
        }

        private void ExitButton_Click (object  sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            datagrid.CanUserAddRows = true;
        }

        private void ChangeButton_Click(object sender, RoutedEventArgs e)
        {
            datagrid.IsReadOnly = false;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = datagrid.SelectedItem as users;
            if (selected == null) return;

            datagrid.CommitEdit(DataGridEditingUnit.Row, true);
            db.users.Remove(selected);   // из базы удалится после SaveChanges
            userList.Remove(selected);   // из списка на экране
            datagrid.Items.Refresh();

        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            datagrid.CommitEdit(DataGridEditingUnit.Row, true);
            db.SaveChanges();
            datagrid.IsReadOnly = true;
            datagrid.Items.Refresh();
        }
    }
}
