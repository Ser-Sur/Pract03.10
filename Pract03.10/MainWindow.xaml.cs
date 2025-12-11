using System.Net.Http.Headers;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pract03._10
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Goods product = new GroceryItems();
        Goods household = new HouseholdChemicals();
        Goods drink = new Drinks();
        List<Goods> goods = new List<Goods>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSaveAdd_Click(object sender, RoutedEventArgs e)
        {
            if (lbList.SelectedIndex != -1)
            {
                Goods tempGoods = (Goods)lbList.SelectedItem;
                int pos = lbList.SelectedIndex;
                if (!string.IsNullOrWhiteSpace(tbName.Text)) tempGoods.ChangeName(tbName.Text);
                if (!string.IsNullOrWhiteSpace(tbPrice.Text) && Double.TryParse(tbPrice.Text, out double price)) tempGoods.ChangePrice(price);
                else if (!Double.TryParse(tbPrice.Text, out price)) MessageBox.Show("Введите удобоваримую цену!");
                if (!string.IsNullOrWhiteSpace(tbQuantity.Text) && Int32.TryParse(tbQuantity.Text, out int quantity)) tempGoods.ChangePrice(quantity);
                else if (Int32.TryParse(tbQuantity.Text, out quantity)) MessageBox.Show("Введите удобоваримое количество!");

                lbList.Items.RemoveAt(pos);
                lbList.Items.Insert(pos, tempGoods);
                goods.RemoveAt(pos);
                goods.Insert(pos, tempGoods);

                tbName.Text = null;
                tbPrice.Text = null;
                tbQuantity.Text = null;
            }
            else if (lbList.SelectedIndex == -1 && !string.IsNullOrWhiteSpace(tbName.Text) && Double.TryParse(tbPrice.Text, out double price) && Int32.TryParse(tbQuantity.Text, out int quantity))
            {
                if (cbProduct.IsChecked == true)
                {
                    product = new GroceryItems(tbName.Text, price, quantity);
                    goods.Add(product);
                    lbList.Items.Add(product);
                }
                if (cbHouseholdChem.IsChecked == true)
                {
                    household = new HouseholdChemicals(tbName.Text, price, quantity);
                    goods.Add(household);
                    lbList.Items.Add(household);
                }
                if (cbDrink.IsChecked == true)
                {
                    drink = new Drinks(tbName.Text, price, quantity);
                    goods.Add(drink);
                    lbList.Items.Add(drink);
                }
                tbName.Text = null;
                tbPrice.Text = null;
                tbQuantity.Text = null;
            }
            else MessageBox.Show("Выберите элемент для изменения, либо введите данные в поля для добавления!!!");
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lbList.SelectedIndex != -1)
            {
                int pos = lbList.SelectedIndex;
                lbList.Items.RemoveAt(pos);
                goods.RemoveAt(pos);
            }
            else MessageBox.Show("Выберите элемент для удаления!!!");
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            goods.Clear();
            lbList.Items.Clear();
            tbName.Text = null;
            tbPrice.Text = null;
            tbQuantity.Text = null;
        }

        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Работа с абстрактными классами.\nАртемкин М. ИСП-31 Практическая работа №9\n\nКласс-коллекция - Магазин\nБазовый абстрактный класс - Товар\nпроизводные классы - Продуктовые товары, Бытовая химия, Напитки.");
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void cbProduct_Click(object sender, RoutedEventArgs e)
        {
            cbProduct.IsChecked = true;
            cbHouseholdChem.IsChecked = false;
            cbDrink.IsChecked = false;
        }

        private void cbHouseholdChem_Click(object sender, RoutedEventArgs e)
        {
            cbProduct.IsChecked = false;
            cbHouseholdChem.IsChecked = true;
            cbDrink.IsChecked = false;
        }

        private void cbDrink_Click(object sender, RoutedEventArgs e)
        {
            cbProduct.IsChecked = false;
            cbHouseholdChem.IsChecked = false;
            cbDrink.IsChecked = true;
        }
    }
}