using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class DataStorage
    {
        public ObservableCollection<Organization> Organizations { get; set; }
        public ObservableCollection<Warehouse> Warehouses { get; set; }
        public ObservableCollection<Product> Products { get; set; }

        public ObservableCollection<Category> Categories { get; set; }
        public ObservableCollection<Manufacturer> Manufacturers { get; set; }
        public ObservableCollection<Supplier> Suppliers { get; set; }

        public ObservableCollection<Invoice> Invoices { get; set; }

        private static DataStorage? _instance;
        public static DataStorage Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new DataStorage();
                return _instance;
            }
        }

        private DataStorage()
        {
            Organizations = new ObservableCollection<Organization>();
            Warehouses = new ObservableCollection<Warehouse>();
            Products = new ObservableCollection<Product>();
            Categories = new ObservableCollection<Category>();
            Manufacturers = new ObservableCollection<Manufacturer>();
            Suppliers = new ObservableCollection<Supplier>();
            Invoices = new ObservableCollection<Invoice>();

            LoadTestData();
        }

        public void LoadTestData()
        {
            Categories.Add(new Category(1, "Электроника"));
            Categories.Add(new Category(2, "Бытовая техника"));
            Categories.Add(new Category(3, "Мебель"));

            Manufacturers.Add(new Manufacturer(1, "Apple"));
            Manufacturers.Add(new Manufacturer(2, "Samsung"));
            Manufacturers.Add(new Manufacturer(3, "IKEA"));

            Suppliers.Add(new Supplier(1, "ООО ТехноТрейд"));
            Suppliers.Add(new Supplier(2, "ООО МебельСнаб"));

            var org1 = new Organization("ООО Ромашка");
            var org2 = new Organization("ИП Иванов");
            Organizations.Add(org1);
            Organizations.Add(org2);

            var wh1 = new Warehouse("Основной склад", "Москва, ул. Ленина 1", org1.Id);
            var wh2 = new Warehouse("Резервный склад", "Москва, ул. Пушкина 2", org1.Id);
            Warehouses.Add(wh1);
            Warehouses.Add(wh2);
            org1.Warehouses.Add(wh1);
            org1.Warehouses.Add(wh2);

            var product1 = new Product("A001", "iPhone 14", "Электроника", "Apple", "ООО ТехноТрейд", 79999m, 10)
            {
                Description = "Новый смартфон Apple"
            };
            var product2 = new Product("A002", "Стул офисный", "Мебель", "IKEA", "ООО МебельСнаб", 5000m, 25)
            {
                Description = "Новый стул IKEA"
            };
            var product3 = new Product("A003", "Samsung TV", "Электроника", "Samsung", "ООО ТехноТрейд", 45000m, 5)
            {
                Description = "Новый телевизор Samsung"
            };

            Products.Add(product1);
            Products.Add(product2);
            Products.Add(product3);

            wh1.Products.Add(product1);
            wh1.Products.Add(product3);
            wh2.Products.Add(product2);

            var invoice1 = new Invoice
            {
                Type = "Входящая",
                WarehouseId = 1,
                Status = "Проведена",
                Date = DateTime.Now.AddDays(-5)
            };
            invoice1.Number = "ВН-001";
            invoice1.Items.Add(new InvoiceItem("A001", "iPhone 14", 5, 79999m));
            invoice1.Items.Add(new InvoiceItem("A002", "Стул офисный", 10, 5000m));

            var invoice2 = new Invoice
            {
                Type = "Исходящая",
                WarehouseId = 1,
                Status = "Проведена",
                Date = DateTime.Now.AddDays(-2)
            };
            invoice2.Number = "ИС-001";
            invoice2.Items.Add(new InvoiceItem("A001", "iPhone 14", 2, 79999m));

            Invoices.Add(invoice1);
            Invoices.Add(invoice2);
        }
    }
}
