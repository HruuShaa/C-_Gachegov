using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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
    /// Логика взаимодействия для Redact.xaml
    /// </summary>
    public partial class Redact : Window
    {
        NewTehEntities db = new NewTehEntities();
        Partner_ currentPartner = new Partner_();
        PartnerProductsRequest_ selectRequest = new PartnerProductsRequest_();
        ProductsRequestComposition selectProduct = new ProductsRequestComposition();
        bool typeRedact;
        public Redact(int idRedact, bool typeRedact)
        {
            InitializeComponent();

            EditProduct.IsEnabled = false;

            // Заполнение ComboBox'ов
            productCB.ItemsSource = db.Product_.ToList();
            partnerTypeCB.ItemsSource = db.TypePartner_.ToList();

            this.typeRedact = typeRedact;

            if (idRedact > 0)
            {
                // Загружаем существующего партнера
                currentPartner = db.Partner_.FirstOrDefault(x => x.id == idRedact);
                if (currentPartner != null)
                {
                    LoadPartnerInfo(currentPartner);

                    // Если редактируем существующую заявку
                    if (typeRedact)
                    {
                        selectRequest = db.PartnerProductsRequest_.FirstOrDefault(x => x.partner == idRedact);
                        if (selectRequest != null)
                        {
                            UpdateList();
                        }
                    }
                }
            }
            else
            {
                // Создаем нового партнера
                currentPartner = new Partner_();
            }
        }

        // Метод загрузки информации о партнере
        private void LoadPartnerInfo(Partner_ partner)
        {
            if (partner != null)
            {
                partnerTypeCB.SelectedItem = db.TypePartner_.FirstOrDefault(x => x.id == partner.type);
                companyNameTB.Text = partner.name;
                directorNameTB.Text = partner.director;
                addressTB.Text = partner.legalAdress;
                rateTB.Text = partner.rate.ToString();
                phoneTB.Text = partner.phone;
                emailTB.Text = partner.email;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Метод сохранения
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (!ValidatePartnerInfo())
            {
                return;
            }

            try
            {
                // Сохраняем информацию о партнере
                SavePartnerInfo();

                if (typeRedact == true && selectRequest != null)
                {
                    // Редактируем существующую заявку
                    var existingProducts = db.ProductsRequestComposition.Where(x => x.request == selectRequest.id).ToList();

                    foreach (ProductsRequestComposition product in listProduct.Items)
                    {
                        var existingProduct = existingProducts.FirstOrDefault(x => x.id == product.id);

                        if (existingProduct != null)
                        {
                            existingProduct.product = product.product;
                            existingProduct.count = product.count;
                            existingProducts.Remove(existingProduct);
                        }
                        else
                        {
                            ProductsRequestComposition newProduct = new ProductsRequestComposition()
                            {
                                request = selectRequest.id,
                                product = product.product,
                                count = product.count
                            };
                            db.ProductsRequestComposition.Add(newProduct);
                        }
                    }
                    foreach (var deletedProduct in existingProducts)
                    {
                        db.ProductsRequestComposition.Remove(deletedProduct);
                    }

                    db.SaveChanges();
                    MessageBox.Show("Успешно сохранено!", "Внимание!");
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    // Создаем новую заявку
                    PartnerProductsRequest_ requestDB = new PartnerProductsRequest_()
                    {
                        partner = currentPartner.id
                    };

                    db.PartnerProductsRequest_.Add(requestDB);
                    db.SaveChanges();

                    // Добавляем продукты
                    foreach (ProductsRequestComposition product in listProduct.Items)
                    {
                        ProductsRequestComposition newProduct = new ProductsRequestComposition()
                        {
                            request = requestDB.id,
                            product = product.product,
                            count = product.count
                        };
                        db.ProductsRequestComposition.Add(newProduct);
                    }

                    db.SaveChanges();
                    MessageBox.Show("Успешно добавлено!", "Внимание!");
                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка!");
            }
        }

        // Валидация информации о партнере
        private bool ValidatePartnerInfo()
        {
            if (partnerTypeCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип партнера!", "Внимание!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(companyNameTB.Text))
            {
                MessageBox.Show("Введите наименование компании!", "Внимание!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(directorNameTB.Text))
            {
                MessageBox.Show("Введите ФИО директора!", "Внимание!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(addressTB.Text))
            {
                MessageBox.Show("Введите адрес!", "Внимание!");
                return false;
            }

            // Валидация рейтинга
            if (string.IsNullOrWhiteSpace(rateTB.Text))
            {
                MessageBox.Show("Введите рейтинг!", "Внимание!");
                return false;
            }

            if (!int.TryParse(rateTB.Text, out int rating) || rating < 0)
            {
                MessageBox.Show("Введите корректный рейтинг (целое неотрицательное число)!", "Внимание!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(phoneTB.Text))
            {
                MessageBox.Show("Введите телефон!", "Внимание!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(emailTB.Text))
            {
                MessageBox.Show("Введите email!", "Внимание!");
                return false;
            }

            // Простая валидация email
            if (!emailTB.Text.Contains("@") || !emailTB.Text.Contains("."))
            {
                MessageBox.Show("Введите корректный email!", "Внимание!");
                return false;
            }

            return true;
        }

        // Сохранение информации о партнере
        private void SavePartnerInfo()
        {
            currentPartner.type = (partnerTypeCB.SelectedItem as TypePartner_)?.id;
            currentPartner.name = companyNameTB.Text.Trim();
            currentPartner.director = directorNameTB.Text.Trim();
            currentPartner.legalAdress = addressTB.Text.Trim();
            currentPartner.rate = int.Parse(rateTB.Text);
            currentPartner.phone = phoneTB.Text.Trim();
            currentPartner.email = emailTB.Text.Trim();

            // Если это новый партнер, добавляем его в базу
            if (currentPartner.id == 0)
            {
                db.Partner_.Add(currentPartner);
            }

            db.SaveChanges();
        }

        // Проверка на вводимые значения для продукта
        private bool CheckText()
        {
            if (productCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите продукт!", "Внимание!");
                return true;
            }

            if (string.IsNullOrWhiteSpace(countProduct.Text))
            {
                MessageBox.Show("Введите количество!", "Внимание!");
                return true;
            }

            if (!int.TryParse(countProduct.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество (больше 0)!", "Внимание!");
                return true;
            }

            return false;
        }

        private void countWarehouse_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(Char.IsDigit);
        }

        // Валидация телефона
        private void Phone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только цифры, +, -, (, ) и пробелы
            e.Handled = !e.Text.All(c => Char.IsDigit(c) || c == '+' || c == '-' || c == '(' || c == ')' || c == ' ');
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (CheckText())
            {
                return;
            }

            listProduct.Items.Remove(selectProduct);

            Product_ productSel = productCB.SelectedItem as Product_;
            int countSel = Convert.ToInt32(countProduct.Text);

            ProductsRequestComposition prc = new ProductsRequestComposition()
            {
                product = productSel.id,
                count = countSel,
            };

            listProduct.Items.Add(prc);

            productCB.SelectedItem = null;
            countProduct.Text = "";

            AddProduct.IsEnabled = true;
            EditProduct.IsEnabled = false;
            saveBtn.IsEnabled = true;
        }

        private void listProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listProduct.SelectedItem == null)
            {
                return;
            }
            try
            {
                ProductsRequestComposition productRequest = listProduct.SelectedItem as ProductsRequestComposition;

                Product_ pro = db.Product_.FirstOrDefault(x => x.id == productRequest.product);

                productCB.SelectedItem = pro;
                countProduct.Text = productRequest.count + "";
                selectProduct = productRequest;
                AddProduct.IsEnabled = false;
                EditProduct.IsEnabled = true;

                saveBtn.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Внимание!");
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (CheckText())
            {
                return;
            }
            try
            {
                Product_ productSel = productCB.SelectedItem as Product_;
                int countSel = Convert.ToInt32(countProduct.Text);

                ProductsRequestComposition prc = new ProductsRequestComposition()
                {
                    product = productSel.id,
                    count = countSel,
                };

                listProduct.Items.Add(prc);

                productCB.SelectedItem = null;
                countProduct.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Внимание!");
            }
        }

        private void UpdateList()
        {
            listProduct.Items.Clear();
            var productList = db.ProductsRequestComposition.Where(x => x.request == selectRequest.id).ToList();

            foreach (var product in productList)
            {
                listProduct.Items.Add(product);
            }
        }

        private void rateTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(Char.IsDigit);
        }

        private void rateTB_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(rateTB.Text))
            {
                if (int.TryParse(rateTB.Text, out int rating))
                {
                    // Ограничиваем рейтинг разумными значениями (например, 0-100)
                    if (rating < 0)
                    {
                        rateTB.Text = "0";
                        MessageBox.Show("Рейтинг не может быть отрицательным!", "Внимание!");
                    }
                    else if (rating > 10)
                    {
                        rateTB.Text = "10";
                        MessageBox.Show("Рейтинг не может быть больше 10!", "Внимание!");
                    }
                }
                else
                {
                    rateTB.Text = "1";
                    MessageBox.Show("Введите корректное числовое значение для рейтинга!", "Внимание!");
                }
            }
            else
            {
                rateTB.Text = "1"; // Значение по умолчанию
            }
        }
    }
}
