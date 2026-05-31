using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// Логика взаимодействия для AddEdditProductPage.xaml
    /// </summary>
    public partial class AddEdditProductPage : Page
    {

        private readonly TreniaContext _db;
        private readonly Tovar? _product;
        private readonly Action _onSaved;

        private string _photo = "picture.png";

        public string NameStr => _product == null ? "Добавление товара" : "Редактирование товара"; 
        public AddEdditProductPage(Tovar? product, TreniaContext db, Action onSaved)
        {
            InitializeComponent();
            _db = db;
            _product = product;
            _onSaved = onSaved;
            DataContext = this;
            ComboboxsesLoad();
            if(_product==null)
            {
                IdBox.Text = "Автоматически";
                ShowPhoto(_photo);
            }
            else
            {

                LoadProduct();
            }
        }

        private void LoadProduct()
        {
            IdBox.Text = _product!.IdTovar.ToString();
            NameTovarBox.Text = _product.Name;
            OpisanieBox.Text = _product.Opisanie;
            SaleBox.Text = _product.Sale.ToString();
            PriceBox.Text = _product.Price.ToString();
            KolSkladBox.Text = _product.KolSklad.ToString();
            CategoryBox.SelectedValue = _product.IdCategory;
            ProizBox.SelectedValue = _product.IdProiz;
            PostavBox.SelectedValue = _product.IdPost;
            EdIzmBox.SelectedValue = _product.IdEdIzm;

            _photo = string.IsNullOrEmpty(_product.Photo) ? "picture.png" : _product.Photo;
            ShowPhoto(_photo);
        }

        private void ShowPhoto(string photo)
        {
            ImagesBox.Source = new BitmapImage(new Uri(photo, UriKind.RelativeOrAbsolute));
        }

        private void ComboboxsesLoad()
        {
            CategoryBox.ItemsSource = _db.Categories.ToList();
            ProizBox.ItemsSource = _db.Proizvoditels.ToList();
            PostavBox.ItemsSource = _db.Postavshicks.ToList();
            EdIzmBox.ItemsSource = _db.EdIzms.ToList();
        }

        private void SaveImages(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpeg;*.png;*.jpg";
            if(dialog.ShowDialog()==true)
            {
                _photo = dialog.FileName;
                ShowPhoto(_photo);
            }
        }

        private void SaveBtn(object sender, RoutedEventArgs e)
        {
            if (NameTovarBox.Text=="")
            {
                MessageBox.Show("Введите наименование товара");
                return;
            }
            if (OpisanieBox.Text == "")
            {
                MessageBox.Show("Введите описание товара");
                return;
            }
            if (SaleBox.Text == "")
            {
                MessageBox.Show("Введите скидку товара");
                return;
            }
            if(!int.TryParse(SaleBox.Text, out int sale))
            {
                MessageBox.Show("Введите корректную скидку товара");
                return;
            }
           if(sale<0)
            {
                MessageBox.Show("скидка не может быть оотрицательной");
                return;
            }
            if (sale > 100)
            {
                MessageBox.Show("скидка не может быть больше 100");
                return;
            }
            if (PriceBox.Text == "")
            {
                MessageBox.Show("Введите цену товара");
                return;
            }
            if (!int.TryParse(PriceBox.Text, out int money))
            {
                MessageBox.Show("Введите корректную цену товара");
                return;
            }
            if (money < 0)
            {
                MessageBox.Show("цена не может быть оотрицательной");
                return;
            }
            if (KolSkladBox.Text == "")
            {
                MessageBox.Show("Введите количество товара");
                return;
            }
            if (!int.TryParse(KolSkladBox.Text, out int kol))
            {
                MessageBox.Show("Введите корректное количество товара");
                return;
            }
            if (kol < 0)
            {
                MessageBox.Show("количество не может быть оотрицательной");
                return;
            }
            if(CategoryBox.SelectedItem is not Category category)
            {
                MessageBox.Show("выберите категорию");
                return;
            }
            if (PostavBox.SelectedItem is not Postavshick post)
            {
                MessageBox.Show("выберите поставщика");
                return;
            }
            if (ProizBox.SelectedItem is not Proizvoditel proiz)
            {
                MessageBox.Show("выберите произврдителя");
                return;
            }
            if (EdIzmBox.SelectedItem is not EdIzm edizm)
            {
                MessageBox.Show("выберите единицу измерения");
                return;
            }
            try
            {
                Tovar product = _product ?? new Tovar { IdTovar = _db.Tovars.Any() ? _db.Tovars.Max(x => x.IdTovar)+1:1};
               

                product.Articul = "ART" + product.IdTovar;
                product.IdCategory = category.IdCategory;
                product.IdProiz = proiz.IdProiz;
                product.IdEdIzm = edizm.IdEdIzm;
                product.IdPost = post.IdPost;
                product.Name = NameTovarBox.Text.Trim();
                product.Photo = _photo;
                product.Price = money;
                product.Sale = sale;
                product.KolSklad = kol;
                product.Opisanie = OpisanieBox.Text.Trim();

                if (_product == null)
                    _db.Tovars.Add(product);
                _db.SaveChanges();
                MessageBox.Show("Успешно сохранено");
                _onSaved?.Invoke();
                NavigationService.GoBack();




            }
            catch
            {
                MessageBox.Show("ошибка");
            }
        }

        private void NazadBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
