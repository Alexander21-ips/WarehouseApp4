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
using System.Collections.ObjectModel;
using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseApp4.Views
{
    public partial class ProductDialogView : Window
    {
        public string Article { get; private set; } = "";
        public string Name { get; private set; } = "";
        public string Category { get; private set; } = "";
        public string Manufacturer { get; private set; } = "";
        public string Supplier { get; private set; } = "";
        public decimal Price { get; private set; } = 0;
        public int StockQuantity { get; private set; } = 0;
        public string Description { get; private set; } = "";

        private ObservableCollection<Category> _categories;
        private ObservableCollection<Manufacturer> _manufacturers;
        private ObservableCollection<Supplier> _suppliers;

        public ProductDialogView()
        {
            InitializeComponent();
            LoadComboBoxData();
        }

        public ProductDialogView(Product product) : this()
        {
            ArticleTextBox.Text = product.Article;
            NameTextBox.Text = product.Name;
            PriceTextBox.Text = product.Price.ToString();
            StockQuantityTextBox.Text = product.StockQuantity.ToString();
            DescriptionTextBox.Text = product.Description ?? "";

            CategoryComboBox.SelectedItem = _categories.FirstOrDefault(c => c.Name == product.Category);
            ManufacturerComboBox.SelectedItem = _manufacturers.FirstOrDefault(m => m.Name == product.Manufacturer);
            SupplierComboBox.SelectedItem = _suppliers.FirstOrDefault(s => s.Name == product.Supplier);
        }

        private void LoadComboBoxData()
        {
            var categoryService = new CategoryService();
            var manufacturerService = new ManufacturerService();
            var supplierService = new SupplierService();

            _categories = categoryService.GetAll();
            _manufacturers = manufacturerService.GetAll();
            _suppliers = supplierService.GetAll();

            CategoryComboBox.ItemsSource = _categories;
            ManufacturerComboBox.ItemsSource = _manufacturers;
            SupplierComboBox.ItemsSource = _suppliers;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text))
            {
                MessageBox.Show("Введите артикул товара!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите наименование товара!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ManufacturerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите производителя!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SupplierComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (price < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(StockQuantityTextBox.Text, out int quantity))
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (quantity < 0)
            {
                MessageBox.Show("Остаток не может быть отрицательным!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Article = ArticleTextBox.Text;
            Name = NameTextBox.Text;
            Category = ((Category)CategoryComboBox.SelectedItem).Name;
            Manufacturer = ((Manufacturer)ManufacturerComboBox.SelectedItem).Name;
            Supplier = ((Supplier)SupplierComboBox.SelectedItem).Name;
            Price = price;
            StockQuantity = quantity;
            Description = DescriptionTextBox.Text ?? "";

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
