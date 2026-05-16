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
    public partial class InvoiceItemDialogView : Window
    {
        private ProductService _productService;
        private int _warehouseId;
        private ObservableCollection<Product> _products;

        public string ProductArticle { get; private set; } = "";
        public string ProductName { get; private set; } = "";
        public int Quantity { get; private set; } = 0;
        public decimal Price { get; private set; } = 0;

        public InvoiceItemDialogView(int warehouseId)
        {
            InitializeComponent();
            _warehouseId = warehouseId;
            _productService = new ProductService();

            LoadProducts();
        }

        private void LoadProducts()
        {
            _products = _productService.GetByWarehouseId(_warehouseId);
            ProductsListView.ItemsSource = _products;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductsListView.SelectedItem as Product;
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ProductArticle = selectedProduct.Article;
            ProductName = selectedProduct.Name;
            Quantity = quantity;
            Price = selectedProduct.Price;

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
