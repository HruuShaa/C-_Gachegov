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

namespace gachSecret
{
    /// <summary>
    /// Логика взаимодействия для SapplerForm.xaml
    /// </summary>
    public partial class SapplerForm : Window
    {
        NewTehEntities db = new NewTehEntities();
        
        public SapplerForm()
        {
            InitializeComponent();
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                PartnerBox.ItemsSource = db.Partner_.ToList();
                PartnerBox.DisplayMemberPath = "name";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            this.Close();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PartnerBox.SelectedItem is Partner_ selectedPartner)
            {
                LoadPartnerProducts(selectedPartner.id);
            }

        }

        // Загрузка продукции выбранного партнера
        private void LoadPartnerProducts(int partnerId)
        {
            try
            {
                var offers = db.OfferedProducts
                .Where(x => x.partner == partnerId).ToList();

                ProductList.ItemsSource = offers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продукции: {ex.Message}", "Ошибка");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MetodForm mf = new MetodForm();
            mf.ShowDialog();
        }
    }
}
