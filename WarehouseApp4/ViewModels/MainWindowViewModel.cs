using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WarehouseApp4.Commands;
using WarehouseData.Models;
using WarehouseData.Services;
using WarehouseApp4.Views;


namespace WarehouseApp4.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private OrganizationService _orgService = new OrganizationService();
        private WarehouseService _whService = new WarehouseService();
        private ProductService _productService = new ProductService();

        public ObservableCollection<Organization> Organizations { get; set; }
        public ObservableCollection<Warehouse> Warehouses { get; set; }
        public ObservableCollection<Product> Products { get; set; }

        private Organization? _selectedOrganization;
        public Organization? SelectedOrganization
        {
            get => _selectedOrganization;
            set
            {
                _selectedOrganization = value;
                OnPropertyChanged();
                LoadWarehouses();
            }
        }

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

        private ObservableCollection<Product> _filteredProducts = new ObservableCollection<Product>();
        public ObservableCollection<Product> FilteredProducts
        {
            get => _filteredProducts;
            set
            {
                _filteredProducts = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddOrganizationCommand { get; set; }
        public ICommand EditOrganizationCommand { get; set; }
        public ICommand DeleteOrganizationCommand { get; set; }

        public ICommand AddWarehouseCommand { get; set; }
        public ICommand EditWarehouseCommand { get; set; }
        public ICommand DeleteWarehouseCommand { get; set; }

        public ICommand AddProductCommand { get; set; }
        public ICommand EditProductCommand { get; set; }
        public ICommand DeleteProductCommand { get; set; }
        public ICommand ImportProductsCommand { get; set; }

        public MainWindowViewModel()
        {
            Organizations = _orgService.GetAll();
            Warehouses = new ObservableCollection<Warehouse>();
            Products = new ObservableCollection<Product>();
            FilteredProducts = new ObservableCollection<Product>();

            AddOrganizationCommand = new RelayCommand(_ => AddOrganization());
            EditOrganizationCommand = new RelayCommand(_ => EditOrganization(), _ => SelectedOrganization != null);
            DeleteOrganizationCommand = new RelayCommand(_ => DeleteOrganization(), _ => SelectedOrganization != null);

            AddWarehouseCommand = new RelayCommand(_ => AddWarehouse(), _ => SelectedOrganization != null);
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
            if (SelectedOrganization != null)
            {
                var warehouses = _whService.GetByOrganizationId(SelectedOrganization.Id);
                foreach (var wh in warehouses)
                    Warehouses.Add(wh);
            }
        }

        private void LoadProducts()
        {
            Products.Clear();
            FilteredProducts.Clear();
            if (SelectedWarehouse != null)
            {
                var products = _productService.GetByWarehouseId(SelectedWarehouse.Id);
                foreach (var p in products)
                {
                    Products.Add(p);
                    FilteredProducts.Add(p);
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

        #region Organization CRUD
        private void AddOrganization()
        {
            var dialog = new Views.OrganizationDialogView();
            if (dialog.ShowDialog() == true)
            {
                if (Organizations.Any(o => o.Name == dialog.OrganizationName))
                {
                    MessageBox.Show("Организация с таким названием уже существует!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newOrg = new Organization(dialog.OrganizationName);
                Organizations.Add(newOrg);
            }
        }

        private void EditOrganization()
        {
            if (SelectedOrganization == null) return;

            var dialog = new Views.OrganizationDialogView(SelectedOrganization.Name);
            if (dialog.ShowDialog() == true)
            {
                SelectedOrganization.Name = dialog.OrganizationName;
                _orgService.Update(SelectedOrganization);
            }
        }

        private void DeleteOrganization()
        {
            if (SelectedOrganization == null) return;

            var dialog = new Views.ConfirmDeleteDialogView(SelectedOrganization.Name);

            if (dialog.ShowDialog() == true)
            {
                _orgService.Delete(SelectedOrganization.Id);
                Organizations.Remove(SelectedOrganization);

                SelectedOrganization = null;
                Warehouses.Clear();
                Products.Clear();
                FilteredProducts.Clear();

                MessageBox.Show("Организация удалена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        #endregion

        #region Warehouse CRUD
        private void AddWarehouse()
        {
            if (SelectedOrganization == null) return;

            var dialog = new Views.WarehouseDialogView();
            if (dialog.ShowDialog() == true)
            {
                var newWarehouse = new Warehouse(
                    dialog.WarehouseName,
                    dialog.WarehouseAddress,
                    SelectedOrganization.Id
                );
                _whService.Add(newWarehouse);
                RefreshWarehousesList();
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
                RefreshWarehousesList();
            }
        }

        private void RefreshWarehousesList()
        {
            var selectedId = SelectedWarehouse?.Id;

            Warehouses.Clear();
            if (SelectedOrganization != null)
            {
                foreach (var wh in _whService.GetByOrganizationId(SelectedOrganization.Id))
                {
                    Warehouses.Add(wh);
                }
            }

            if (selectedId.HasValue)
            {
                SelectedWarehouse = Warehouses.FirstOrDefault(w => w.Id == selectedId.Value);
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
                RefreshWarehousesList();

                if (SelectedWarehouse == SelectedWarehouse)
                {
                    SelectedWarehouse = null;
                    Products.Clear();
                    FilteredProducts.Clear();
                }
            }
        }
        #endregion

        #region Product CRUD
        private void AddProduct()
        {
            if (SelectedWarehouse == null) return;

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
                RefreshProductsList();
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
                RefreshProductsList();
            }
        }

        private void RefreshProductsList()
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

        private void ImportProducts()
        {
            if (SelectedWarehouse == null)
            {
                MessageBox.Show("Сначала выберите склад!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            dialog.Title = "Выберите CSV файл для импорта товаров";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var lines = System.IO.File.ReadAllLines(dialog.FileName);
                    int imported = 0;
                    int errors = 0;

                    int startLine = 0;
                    if (lines.Length > 0 && lines[0].Contains("Артикул"))
                    {
                        startLine = 1;
                    }

                    for (int i = startLine; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i]))
                            continue;

                        var parts = lines[i].Split(',');

                        if (parts.Length >= 7)
                        {
                            try
                            {
                                decimal price = 0;
                                decimal.TryParse(parts[5].Trim().Replace('.', ','), out price);

                                int quantity = 0;
                                int.TryParse(parts[6].Trim(), out quantity);

                                var product = new Product
                                {
                                    Article = parts[0].Trim(),
                                    Name = parts[1].Trim(),
                                    Category = parts[2].Trim(),
                                    Manufacturer = parts[3].Trim(),
                                    Supplier = parts[4].Trim(),
                                    Price = price,
                                    StockQuantity = quantity,
                                };

                                _productService.AddToWarehouse(product, SelectedWarehouse.Id);
                                imported++;
                            }
                            catch (Exception ex)
                            {
                                errors++;
                                System.Diagnostics.Debug.WriteLine($"Ошибка импорта строки {i}: {ex.Message}");
                            }
                        }
                        else
                        {
                            errors++;
                        }
                    }

                    RefreshProductsList();

                    MessageBox.Show($"Импорт завершён!\nДобавлено: {imported}\nОшибок: {errors}",
                        "Импорт товаров", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при импорте: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        #endregion

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
