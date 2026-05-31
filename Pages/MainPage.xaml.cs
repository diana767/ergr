using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private readonly TreniaContext _db = new TreniaContext();

        private ObservableCollection<Tovar> _allTovars = new ObservableCollection<Tovar>();

        public User Currentuser { get; set; }

        public MainPage(User user)
        {
            InitializeComponent();
            Currentuser = user;
            DataContext = this;
            Sort.SelectedIndex = 0;
            LoadProduct();
            SuppliersLoad();
            ByIdRole();
        }

        private void ByIdRole()
        {
          if (Currentuser.IdRole==1)
            {
                AddBtn.Visibility = Visibility.Visible;
                DeleteBtn.Visibility = Visibility.Visible;
                OrdersBtn.Visibility = Visibility.Visible;
                FilterPanel.Visibility = Visibility.Visible;
            }
          else
            if (Currentuser.IdRole == 2)
            {
                AddBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Visible;
                FilterPanel.Visibility = Visibility.Visible;
            }
          else
            {
                AddBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Collapsed;
                FilterPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void SuppliersLoad()
        {
            var suppliers = _db.Postavshicks.ToList();
            suppliers.Insert(0, new Postavshick { IdPost = 0, Name = "Все поставщики" });
            PostavBox.ItemsSource = suppliers;
            PostavBox.SelectedIndex = 0;
        }

        private void LoadProduct()
        {
            var product = _db.Tovars
                .Include(x=>x.IdCategoryNavigation)
                 .Include(x => x.IdEdIzmNavigation)
                  .Include(x => x.IdPostNavigation)
                   .Include(x => x.IdProizNavigation)
                .ToList();
            _allTovars = new ObservableCollection<Tovar>(product);
            AplyFilters();

        }

        private void AplyFilters()
        {
            var quest = _db.Tovars.AsEnumerable();
            if(!string.IsNullOrEmpty(PoiskBox.Text))
            {
                string text = PoiskBox.Text.ToLower();

                quest = quest.Where(x =>
                (x.Articul != null && x.Articul.ToLower().Contains(text)) ||
                 (x.Name != null && x.Name.ToLower().Contains(text)) ||
                  (x.Opisanie != null && x.Opisanie.ToLower().Contains(text)) ||
                   (x.IdPostNavigation.Name != null && x.IdPostNavigation.Name.ToLower().Contains(text)) ||
                    (x.IdProizNavigation.Name != null && x.IdProizNavigation.Name.ToLower().Contains(text)) ||
                     (x.IdEdIzmNavigation.EdIzm1 != null && x.IdEdIzmNavigation.EdIzm1.ToLower().Contains(text)));
            }

            if(PostavBox.SelectedItem is Postavshick suppliers && suppliers.IdPost!=0)
            {
                quest = quest.Where(x => x.IdPost == suppliers.IdPost);
            }
            if(Sort.SelectedIndex==1)
            {
                quest = quest.OrderBy(x => x.KolSklad);
            }
            else
                if (Sort.SelectedIndex == 2)
            {
                quest = quest.OrderByDescending(x => x.KolSklad);
            }
            else
            {
                quest = quest.OrderBy(x => x.IdTovar);
            }

            ProductList.ItemsSource = new ObservableCollection<Tovar>(quest);
        }

        private void Vixod(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void PoiskBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            AplyFilters();
        }

        private void Sort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplyFilters();
        }

        private void PostavBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplyFilters();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEdditProductPage(null, _db, LoadProduct));
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if(ProductList.SelectedItem is not Tovar product)
            {
                MessageBox.Show("Выберите товар для удаления");
                return;
            }
            var isOnOrders = _db.SostavZakazs.Any(x => x.IdTovar == product.IdTovar);

            if(isOnOrders)
            {
                MessageBox.Show("Нельзя удалить товар который существует в заказе");
                return;
            }
            var rez = MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButton.YesNo);
            if(rez==MessageBoxResult.No)
            {
                return;
            }
            try
            {
                _db.Tovars.Remove(product);
                _db.SaveChanges();
                LoadProduct();
                MessageBox.Show("Товар удален!");


            }catch(Exception ex)
            {
                MessageBox.Show("Ошибка");
            }
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(Currentuser, _db));
        }

        private void ProductList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Currentuser.IdRole==1&&ProductList.SelectedItem is Tovar product)
            {
                NavigationService.Navigate(new AddEdditProductPage(product, _db, LoadProduct));
            }
        }
    }
}
