using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using Microsoft.Win32;

namespace TypicalProject
{
    /// <summary>
    /// Логика взаимодействия для SellerWindow.xaml
    /// </summary>
    public partial class SellerWindow : Window
    {
        TypicalDBEntities db = new TypicalDBEntities();
        users currentUser;
        ObservableCollection<products> myProducts;
        public SellerWindow(users user)
        {
            InitializeComponent();
            currentUser = user;
            Welcome_label.Content = $"Привет, {user.first_name} {user.second_name} {user.last_name}";

            // только товары этого продавца
            myProducts = new ObservableCollection<products>(
                db.products.Where(p => p.seller_id == user.id).ToList());
            productsGrid.ItemsSource = myProducts;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var product = new products
            {
                product_name = "Новый товар",
                article = Guid.NewGuid().ToString("N").Substring(0, 8), // артикул уникален
                price = 0,
                seller_id = currentUser.id
            };
            db.products.Add(product);
            myProducts.Add(product);
            productsGrid.ScrollIntoView(product);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = productsGrid.SelectedItem as products;
            if (selected == null) return;

            if (MessageBox.Show("Удалить выбранный товар?", "Подтверждение",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            productsGrid.CommitEdit(DataGridEditingUnit.Row, true);
            db.products.Remove(selected);   // из базы удалится после «Сохранить»
            myProducts.Remove(selected);    // с экрана сразу
        }

        private void ChangePhoto_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button)?.Tag as products;
            if (product == null) return;

            var dialog = new OpenFileDialog { Filter = "Изображения|*.jpg;*.jpeg;*.png" };
            if (dialog.ShowDialog() != true) return;

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Photos");
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + Path.GetExtension(dialog.FileName);
            File.Copy(dialog.FileName, Path.Combine(folder, fileName));

            product.photo = fileName;       // в базу попадёт после «Сохранить»
            productsGrid.Items.Refresh();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            productsGrid.CommitEdit(DataGridEditingUnit.Row, true);
            try
            {
                db.SaveChanges();
                MessageBox.Show("Изменения сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить: " + (ex.InnerException?.InnerException?.Message ?? ex.Message));
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            ShopWindow window = new ShopWindow(currentUser);
            window.Show();
            this.Close();
        }
    }
}
