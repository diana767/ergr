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
    /// Логика взаимодействия для AddOrdersEdditPage.xaml
    /// </summary>
    public partial class AddOrdersEdditPage : Page
    {
        private readonly TreniaContext _db;
        private readonly Zakaz? _product;
        private readonly Action _onSaved;

        public string NameStr => _product == null ? "Добавление товара" : "Редактирование товара";
        public AddOrdersEdditPage(Zakaz? orders, TreniaContext db, Action onSaves)
        {
            InitializeComponent();
            _product = orders;
            _db = db;
            _onSaved = onSaves;
            DataContext = this;
            ComboboxsesLoad();
            if(_product==null)
            {
                DateZak.SelectedDate = DateTime.Now;
                DateDost.SelectedDate = DateTime.Now.AddDays(3);
            }
            else
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            AdresBox.Text = _product!.IdZakaz.ToString();
            StatusBox.SelectedValue = _product.IdStatus;
            AdresBox.SelectedValue = _product.IdAdres;
            DateZak.SelectedDate = _product.DataZak.ToDateTime(TimeOnly.MinValue);
            DateDost.SelectedDate = _product.DataDost.ToDateTime(TimeOnly.MinValue);
        }

        private void ComboboxsesLoad()
        {
            StatusBox.ItemsSource = _db.Statuses.ToList();
            AdresBox.ItemsSource = _db.PunctVidaches.ToList();

        }

        private void SaveBtn(object sender, RoutedEventArgs e)
        {
            if (StatusBox.SelectedItem is not Status status)
            {
                MessageBox.Show("Выберите статус");
                return;
            }

            if (AdresBox.SelectedItem is not PunctVidach adres)
            {
                MessageBox.Show("Выберите пункт выдачи");
                return;
            }

            if (DateZak.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату заказа");
                return;
            }

            if (DateDost.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату доставки");
                return;
            }

            try
            {
                Zakaz orderd = _product ?? new Zakaz();

                if (_product == null)
                {
                    orderd.IdZakaz = _db.Zakazs.Any() ? _db.Zakazs.Max(x => x.IdZakaz) + 1 : 1;
                    orderd.IdUser = _db.Users.Any() ? _db.Users.First().IdUser : 1;
                    _db.Zakazs.Add(orderd);
                }

                orderd.IdStatus = status.IdStatus;
                orderd.IdAdres = adres.IdPuncta;
                orderd.DataZak = DateOnly.FromDateTime(DateZak.SelectedDate.Value);
                orderd.DataDost = DateOnly.FromDateTime(DateDost.SelectedDate.Value);

                _db.SaveChanges();
                MessageBox.Show("Успешно сохранено");
                _onSaved?.Invoke();
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void NazadBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
