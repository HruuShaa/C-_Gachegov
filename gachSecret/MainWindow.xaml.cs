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

namespace gachSecret
{

    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        NewTehEntities db = new NewTehEntities();
        List<PartnerProductsRequest_> partnersRequest = new List<PartnerProductsRequest_>();

        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void listview_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateList();
        }


        //Метод обновления списка
        private void UpdateList()
        {
            listview.Items.Clear();
            partnersRequest = db.PartnerProductsRequest_.ToList();
            for (int i = 0; i < partnersRequest.Count; i++)
            {
                Border border = new Border();
                border.BorderBrush = Brushes.Black;
                border.BorderThickness = new Thickness(1);
                WrapPanel wpMain = new WrapPanel();

                border.Margin = new Thickness(5, 5, 5, 5);

                WrapPanel wpLeft = new WrapPanel();
                wpLeft.Orientation = Orientation.Vertical;

                Grid wpRight = new Grid();

                wpMain.Height = 120;
                wpMain.Width = 730;

                wpLeft.Height = 120;
                wpLeft.Width = 445;
                wpLeft.Margin = new Thickness(20, 15, 0, 0);

                wpRight.Height = 100;
                wpRight.Width = 250;
                wpRight.VerticalAlignment = VerticalAlignment.Center;

                wpMain.Children.Add(wpLeft);
                wpMain.Children.Add(wpRight);
                border.Child = wpMain;


                TextBlock typeAndName = new TextBlock();
                typeAndName.FontSize = 16;
                typeAndName.Text = partnersRequest[i].Partner_.TypePartner_.name + " | " + partnersRequest[i].Partner_.name;

                TextBlock AddressText = new TextBlock();
                AddressText.Text = partnersRequest[i].Partner_.legalAdress;
                AddressText.Margin = new Thickness(0);

                TextBlock PhoneText = new TextBlock();
                PhoneText.Text = "+7 " + partnersRequest[i].Partner_.phone;
                PhoneText.Margin = new Thickness(0);

                TextBlock RateText = new TextBlock();
                RateText.Text = "Рейтинг: " + partnersRequest[i].Partner_.rate;
                RateText.Margin = new Thickness(0);

                TextBlock Redacttb = new TextBlock();
                Redacttb.Background = Brushes.LightGray;
                Redacttb.Text = "Изменить";
                Redacttb.Padding = new Thickness(5);
                Redacttb.Uid = Convert.ToString(partnersRequest[i].id);
                Redacttb.MouseDown += new MouseButtonEventHandler(onClickRedact);

                double fullPrice = 0;
                int idRequest = partnersRequest[i].id;

                var listProductRequest = db.ProductsRequestComposition.Where(x => x.request == idRequest).ToList();

                foreach(var productInList in listProductRequest)
                {
                    fullPrice += Convert.ToDouble(productInList.Product_.minPrice * productInList.count);
                }
                    
                    

                TextBlock CostPartia = new TextBlock();
                CostPartia.FontSize = 16;
                CostPartia.Text = "Стоимость: " + fullPrice.ToString("F2") + " р.";
                CostPartia.VerticalAlignment = VerticalAlignment.Center;

                wpLeft.Children.Add(typeAndName);
                wpLeft.Children.Add(AddressText);
                wpLeft.Children.Add(PhoneText);
                wpLeft.Children.Add(RateText);
                wpLeft.Children.Add(Redacttb);

                wpRight.Children.Add(CostPartia);

                listview.Items.Add(border);
            }
        }


        //Кнопка изменения материала
        private void onClickRedact(object sender, MouseButtonEventArgs e)
        {
            System.Windows.Point mousePosition = Mouse.GetPosition(this);
            IInputElement element = InputHitTest(mousePosition);
            int elementID = Convert.ToInt32((element as FrameworkElement)?.Uid);
            Redact red = new Redact(elementID, true);

            if(red.ShowDialog() == true)
            {
                db = new NewTehEntities();
                UpdateList();
            }
        }

        //Кнопка добавления материала
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Redact red = new Redact(-1, false);

            if (red.ShowDialog() == true)
            {
                db = new NewTehEntities();
                UpdateList();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            SapplerForm sf = new SapplerForm();
            sf.Show();
            this.Close();
        }
    }
}
