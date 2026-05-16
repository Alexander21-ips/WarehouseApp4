using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class CategoryService
    {
        private DataStorage _storage = DataStorage.Instance;

        public ObservableCollection<Category> GetAll()
        {
            return _storage.Categories;
        }
    }

    public class ManufacturerService
    {
        private DataStorage _storage = DataStorage.Instance;

        public ObservableCollection<Manufacturer> GetAll()
        {
            return _storage.Manufacturers;
        }
    }

    public class SupplierService
    {
        private DataStorage _storage = DataStorage.Instance;

        public ObservableCollection<Supplier> GetAll()
        {
            return _storage.Suppliers;
        }
    }
}
