using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using WarehouseApp4.Commands;
using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseApp4.ViewModels
{
    public class WarehousesViewModel : INotifyPropertyChanged
    {
        private Organization _currentOrganization;
        private WarehouseService _whService;
        private ProductService _productService;

        public ObservableCollection<Warehouse> Warehouses { get; set; }
        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<Product> FilteredProducts { get; set; }

        private Warehouse? _selectedWarehouse;
        public Warehouse? SelectedWarehouse
        {
            get => _selectedWarehouse;
            set
            {
                _selectedWarehouse = value;
                OnPropertyChanged();
                LoadProducts();
            }
        }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
            }
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterProducts();
            }
        }

        private string _organizationName;
        public string OrganizationName
        {
            get => _organizationName;
            set
            {
                _organizationName = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand AddWarehouseCommand { get; set; }
        public RelayCommand EditWarehouseCommand { get; set; }
        public RelayCommand DeleteWarehouseCommand { get; set; }
        public RelayCommand AddProductCommand { get; set; }
        public RelayCommand EditProductCommand { get; set; }
        public RelayCommand DeleteProductCommand { get; set; }
        public RelayCommand ImportProductsCommand { get; set; }

        public WarehousesViewModel(Organization organization)
        {
            _currentOrganization = organization;
            OrganizationName = organization.Name;
            _whService = new WarehouseService();
            _productService = new ProductService();

            Warehouses = new ObservableCollection<Warehouse>();
            Products = new ObservableCollection<Product>();
            FilteredProducts = new ObservableCollection<Product>();

            LoadWarehouses();

            AddWarehouseCommand = new RelayCommand(_ => AddWarehouse());
            EditWarehouseCommand = new RelayCommand(_ => EditWarehouse(), _ => SelectedWarehouse != null);
            DeleteWarehouseCommand = new RelayCommand(_ => DeleteWarehouse(), _ => SelectedWarehouse != null);
            AddProductCommand = new RelayCommand(_ => AddProduct(), _ => SelectedWarehouse != null);
            EditProductCommand = new RelayCommand(_ => EditProduct(), _ => SelectedProduct != null);
            DeleteProductCommand = new RelayCommand(_ => DeleteProduct(), _ => SelectedProduct != null);
            ImportProductsCommand = new RelayCommand(_ => ImportProducts(), _ => SelectedWarehouse != null);
        }

        private void LoadWarehouses()
        {
            Warehouses.Clear();
            foreach (var wh in _whService.GetByOrganizationId(_currentOrganization.Id))
            {
                Warehouses.Add(wh);
            }
        }

        private void LoadProducts()
        {
            Products.Clear();
            FilteredProducts.Clear();
            if (SelectedWarehouse != null)
            {
                foreach (var product in _productService.GetByWarehouseId(SelectedWarehouse.Id))
                {
                    Products.Add(product);
                    FilteredProducts.Add(product);
                }
            }
        }

        private void FilterProducts()
        {
            FilteredProducts.Clear();
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                foreach (var p in Products)
                    FilteredProducts.Add(p);
            }
            else
            {
                foreach (var p in Products)
                {
                    if (p.Name.ToLower().Contains(SearchText.ToLower()) ||
                        p.Article.ToLower().Contains(SearchText.ToLower()))
                        FilteredProducts.Add(p);
                }
            }
        }

        private void AddWarehouse()
        {
            var dialog = new Views.WarehouseDialogView();
            if (dialog.ShowDialog() == true)
            {
                var newWh = new Warehouse(dialog.WarehouseName, dialog.WarehouseAddress, _currentOrganization.Id);
                _whService.Add(newWh);
                LoadWarehouses();
            }
        }

        private void EditWarehouse()
        {
            if (SelectedWarehouse == null) return;

            var dialog = new Views.WarehouseDialogView(SelectedWarehouse.Name, SelectedWarehouse.Address);
            if (dialog.ShowDialog() == true)
            {
                SelectedWarehouse.Name = dialog.WarehouseName;
                SelectedWarehouse.Address = dialog.WarehouseAddress;
                _whService.Update(SelectedWarehouse);
                LoadWarehouses();
            }
        }

        private void DeleteWarehouse()
        {
            if (SelectedWarehouse == null) return;

            var result = MessageBox.Show($"Удалить склад '{SelectedWarehouse.Name}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _whService.Delete(SelectedWarehouse.Id);
                LoadWarehouses();
                SelectedWarehouse = null;
                Products.Clear();
                FilteredProducts.Clear();
            }
        }

        private void AddProduct()
        {
            if (SelectedWarehouse == null)
            {
                MessageBox.Show("Сначала выберите склад!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new Views.ProductDialogView();
            if (dialog.ShowDialog() == true)
            {
                var newProduct = new Product
                {
                    Article = dialog.Article,
                    Name = dialog.Name,
                    Category = dialog.Category,
                    Manufacturer = dialog.Manufacturer,
                    Supplier = dialog.Supplier,
                    Price = dialog.Price,
                    StockQuantity = dialog.StockQuantity,
                    Description = dialog.Description
                };
                _productService.AddToWarehouse(newProduct, SelectedWarehouse.Id);
                LoadProducts();
            }
        }

        private void EditProduct()
        {
            if (SelectedProduct == null) return;

            var dialog = new Views.ProductDialogView(SelectedProduct);
            if (dialog.ShowDialog() == true)
            {
                SelectedProduct.Article = dialog.Article;
                SelectedProduct.Name = dialog.Name;
                SelectedProduct.Category = dialog.Category;
                SelectedProduct.Manufacturer = dialog.Manufacturer;
                SelectedProduct.Supplier = dialog.Supplier;
                SelectedProduct.Price = dialog.Price;
                SelectedProduct.StockQuantity = dialog.StockQuantity;
                SelectedProduct.Description = dialog.Description;
                _productService.Update(SelectedProduct);
                LoadProducts();
            }
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null) return;

            var result = MessageBox.Show($"Удалить товар '{SelectedProduct.Name}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _productService.Delete(SelectedProduct.Article);
                LoadProducts();
            }
        }

        public void RefreshProducts()
        {
            LoadProducts();
        }

        private void ImportProducts()
        {
            if (SelectedWarehouse == null) return;

            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "CSV files (*.csv)|*.csv";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var lines = System.IO.File.ReadAllLines(dialog.FileName);
                    int imported = 0;

                    int startLine = lines[0].Contains("Артикул") ? 1 : 0;

                    for (int i = startLine; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i])) continue;

                        var parts = lines[i].Split(',');
                        if (parts.Length >= 7)
                        {
                            var product = new Product
                            {
                                Article = parts[0].Trim(),
                                Name = parts[1].Trim(),
                                Category = parts[2].Trim(),
                                Manufacturer = parts[3].Trim(),
                                Supplier = parts[4].Trim(),
                                Price = decimal.TryParse(parts[5].Trim(), out var price) ? price : 0,
                                StockQuantity = int.TryParse(parts[6].Trim(), out var qty) ? qty : 0
                            };
                            _productService.AddToWarehouse(product, SelectedWarehouse.Id);
                            imported++;
                        }
                    }

                    LoadProducts();
                    MessageBox.Show($"Импортировано {imported} товаров", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
