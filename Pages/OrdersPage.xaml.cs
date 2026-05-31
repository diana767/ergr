using Microsoft.EntityFrameworkCore;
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
using WpfApp10.Models;

namespace WpfApp10.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private readonly TreniaContext _db;
        private readonly User CurrentUser;
        public OrdersPage(User user, TreniaContext db)
        {
            InitializeComponent();
            CurrentUser = user;
            _db = db;
            DataContext = this;

            if(CurrentUser.IdRole!=1)
            {
                AddBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
            }
            LoadProduct();
        }

        private void LoadProduct()
        {
            Ordsers.ItemsSource = _db.Zakazs
                .Include(x=>x.IdAdresNavigation)
                .Include(x => x.IdStatusNavigation)
                .Include(x => x.IdUserNavigation)
                 .ToList();

        }

        private void Ordsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CurrentUser.IdRole==1&& Ordsers.SelectedItem is Zakaz orders)
            {
                NavigationService.Navigate(new AddOrdersEdditPage(orders, _db, LoadProduct));
            }

        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddOrdersEdditPage(null, _db, LoadProduct));
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Ordsers.SelectedItem is not Zakaz product)
            {
                MessageBox.Show("Выберите заказ для удаления");
                return;
            }
            var rez = MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButton.YesNo);
            if (rez == MessageBoxResult.No)
            {
                return;
            }
            try
            {
                _db.Database.ExecuteSqlInterpolated($"DELETE FROM SostavZakaz WHERE IdZakaz ={product.IdZakaz}");
                _db.Zakazs.Remove(product);
                _db.SaveChanges();
                LoadProduct();
                MessageBox.Show("Заказ удален!");


            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка");
            }
        }

        private void Vixod(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
