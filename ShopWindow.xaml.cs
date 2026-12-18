using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
    /// Логика взаимодействия для ShopWindow.xaml
    /// </summary>
    public partial class ShopWindow : Window
    {
        TypicalDBEntities db = new TypicalDBEntities();
        users user;
        ObservableCollection<products> cart = new ObservableCollection<products>();
        public ShopWindow(users user)
        {
            InitializeComponent();
            
            Welcome_label.Content = $"Привет, {user.first_name + " " + user.second_name + " " + user.last_name}";
            
            productsList.ItemsSource = db.products.ToList();
            
            this.user = user;
            
            cartList.ItemsSource = cart;

            if (user.type != 3)
            {
                SellerButton.Visibility = Visibility.Hidden;
            }
            else
            {
                SellerButton.Visibility = Visibility.Visible;
            }

            cart = new ObservableCollection<products>(
                db.user_cart.Where(c => c.user_id == user.id)
                .Select(c => c.products)
                .ToList());
            cartList.ItemsSource = cart;
            UpdateTotal();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button)?.Tag as products;

            if (cart.Any(p => p.id == product.id))
            {
                MessageBox.Show("Этот товар уже есть в корзине");
                return;
            }
            else
            {
                db.user_cart.Add(new user_cart { user_id = user.id, product_id = product.id, quantity = 1 });
                db.SaveChanges();
                cart.Add(product);
                UpdateTotal();
                MessageBox.Show("товар добавлен");
            }
        }

        private void RemoveFromCart_Click (object sender, RoutedEventArgs e)
        {
            var product = (sender as Button)?.Tag as products;
            
            var item = db.user_cart.FirstOrDefault(c => c.user_id == user.id && c.product_id == product.id);
            if (item != null)
            {
                db.user_cart.Remove(item);
                db.SaveChanges();
            }
            cart.Remove(product);
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            TotalLabel.Content = $"Итого: {cart.Sum(p => p.price)} рублей";
        }

        private void Seller_Click(object sender, RoutedEventArgs e)
        {
            SellerWindow window = new SellerWindow(user);
            window.Show();
            this.Close();
        }
    }
}
