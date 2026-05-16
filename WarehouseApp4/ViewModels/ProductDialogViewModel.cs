using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WarehouseApp4.Commands;
using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseApp4.ViewModels
{
    public class ProductDialogViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Category> Categories { get; set; }
        public ObservableCollection<Manufacturer> Manufacturers { get; set; }
        public ObservableCollection<Supplier> Suppliers { get; set; }

        private string _article = "";
        private string _name = "";
        private string _category = "";
        private string _manufacturer = "";
        private string _supplier = "";
        private decimal _price = 0;
        private int _stockQuantity = 0;
        private string _description = "";

        private Category? _selectedCategory;
        private Manufacturer? _selectedManufacturer;
        private Supplier? _selectedSupplier;

        public string Article
        {
            get => _article;
            set { _article = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public string Manufacturer
        {
            get => _manufacturer;
            set { _manufacturer = value; OnPropertyChanged(); }
        }

        public string Supplier
        {
            get => _supplier;
            set { _supplier = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public int StockQuantity
        {
            get => _stockQuantity;
            set { _stockQuantity = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                if (value != null)
                    Category = value.Name;
                OnPropertyChanged();
            }
        }

        public Manufacturer? SelectedManufacturer
        {
            get => _selectedManufacturer;
            set
            {
                _selectedManufacturer = value;
                if (value != null)
                    Manufacturer = value.Name;
                OnPropertyChanged();
            }
        }

        public Supplier? SelectedSupplier
        {
            get => _selectedSupplier;
            set
            {
                _selectedSupplier = value;
                if (value != null)
                    Supplier = value.Name;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public bool IsSaved { get; private set; } = false;

        public ProductDialogViewModel(Product? product = null)
        {
            var categoryService = new CategoryService();
            var manufacturerService = new ManufacturerService();
            var supplierService = new SupplierService();

            Categories = categoryService.GetAll();
            Manufacturers = manufacturerService.GetAll();
            Suppliers = supplierService.GetAll();

            if (product != null)
            {
                Article = product.Article;
                Name = product.Name;
                Category = product.Category;
                Manufacturer = product.Manufacturer;
                Supplier = product.Supplier;
                Price = product.Price;
                StockQuantity = product.StockQuantity;
                Description = product.Description ?? "";

                SelectedCategory = Categories.FirstOrDefault(c => c.Name == product.Category);
                SelectedManufacturer = Manufacturers.FirstOrDefault(m => m.Name == product.Manufacturer);
                SelectedSupplier = Suppliers.FirstOrDefault(s => s.Name == product.Supplier);
            }

            SaveCommand = new RelayCommand(_ => Save(), _ => Validate());
            CancelCommand = new RelayCommand(_ => Cancel());
        }

        private bool Validate()
        {
            return !string.IsNullOrWhiteSpace(Article) &&
                   !string.IsNullOrWhiteSpace(Name) &&
                   Price >= 0 &&
                   StockQuantity >= 0;
        }

        private void Save() => IsSaved = true;
        private void Cancel() => IsSaved = false;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
