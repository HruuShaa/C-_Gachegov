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
    /// Логика взаимодействия для MetodForm.xaml
    /// </summary>
    public partial class MetodForm : Window
    {
        NewTehEntities db = new NewTehEntities();
        public MetodForm()
        {
            InitializeComponent();
            productCB.ItemsSource = db.ProductType_.ToList();
            materialCB.ItemsSource = db.MaterialType_.ToList();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                int idProduct = (productCB.SelectedItem as ProductType_).id;
                int idMaterial = (materialCB.SelectedItem as MaterialType_).id;

                int required = Convert.ToInt32(countTB.Text);
                int warehouse = Convert.ToInt32(countwhTB.Text);

                double width = Convert.ToDouble(widthTB.Text);
                double height = Convert.ToDouble(heightTB.Text);

                int result = MethodRashet(idProduct, idMaterial, required, warehouse, height, width);

                if (result == -1)
                    MessageBox.Show("Нет результата, неправильные данные!", "Внимание!");
                else
                    MessageBox.Show("Результат: " + result, "Внимание!");
            }
            catch
            {
                MessageBox.Show("Введите данные корректно!", "Внимание!");
            }


        }

        public int MethodRashet(int idTypeProduct, int idTypeMaterial, int requiredCount, int warehouseCount, double height, double width)
        {
            var productType = db.ProductType_.FirstOrDefault(x => x.id == idTypeProduct);
            var materialType = db.MaterialType_.FirstOrDefault(x => x.id == idTypeMaterial);

            if (productType == null || materialType == null)
                return -1;

            if (requiredCount <= 0 || height <= 0 || width <= 0 || warehouseCount < 0)
                return -1;

            int toProduce = requiredCount - warehouseCount;
            if (toProduce <= 0)
                return 0;

            double materialPerUnit =
                height * width * Convert.ToDouble(productType.defectRateProduct);

            double wastePercent = Convert.ToDouble(materialType.defectRateMaterial);
            double materialWithWaste = materialPerUnit * (1 + wastePercent / 100.0);

            double total = materialWithWaste * toProduce;

            return (int)Math.Ceiling(total);
        }
    }
}
