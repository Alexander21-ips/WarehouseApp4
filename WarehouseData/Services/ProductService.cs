using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Numerics;
using System.Text;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class ProductService : IDataService<Product>
    {
        private DataStorage _storage = DataStorage.Instance;

        public ObservableCollection<Product> GetAll()
        {
            return _storage.Products;
        }

        public ObservableCollection<Product> GetByWarehouseId(int warehouseId)
        {
            var warehouse = _storage.Warehouses.FirstOrDefault(w => w.Id == warehouseId);
            if (warehouse != null)
                return new ObservableCollection<Product>(warehouse.Products);
            return new ObservableCollection<Product>();
        }

        public Product? GetById(object id)
        {
            string searchStr = id.ToString() ?? "";
            return _storage.Products.FirstOrDefault(p =>
                p.Article == searchStr || p.Id.ToString() == searchStr);
        }


        public Product? GetByArticle(string article)
        {
            return _storage.Products.FirstOrDefault(p => p.Article == article);
        }

        public void Add(Product item)
        {
            ValidateProduct(item);
            _storage.Products.Add(item);
        }

        public void AddToWarehouse(Product item, int warehouseId)
        {
            Add(item);

            var warehouse = _storage.Warehouses.FirstOrDefault(w => w.Id == warehouseId);
            if (warehouse != null && !warehouse.Products.Contains(item))
                warehouse.Products.Add(item);
        }

        public void Update(Product item)
        {
            ValidateProduct(item);

            var existing = GetById(item.Article);
            if (existing != null)
            {
                existing.Name = item.Name;
                existing.Category = item.Category;
                existing.Manufacturer = item.Manufacturer;
                existing.Supplier = item.Supplier;
                existing.Price = item.Price;
                existing.StockQuantity = item.StockQuantity;
                existing.PhotoPath = item.PhotoPath;
            }
        }

        public void Delete(object id)
        {
            var product = GetById(id);
            if (product != null)
            {
                foreach (var warehouse in _storage.Warehouses)
                {
                    if (warehouse.Products.Contains(product))
                        warehouse.Products.Remove(product);
                }
                _storage.Products.Remove(product);
            }
        }

        public void ChangeStockQuantity(string article, int quantityChange)
        {
            var product = GetById(article);
            if (product != null)
            {
                product.StockQuantity += quantityChange;
                if (product.StockQuantity < 0)
                    product.StockQuantity = 0;
            }
        }

        private void ValidateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Article))
                throw new ArgumentException("Артикул не может быть пустым");
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Название товара не может быть пустым");
            if (product.Price < 0)
                throw new ArgumentException("Цена не может быть отрицательной");
            if (product.StockQuantity < 0)
                throw new ArgumentException("Остаток не может быть отрицательным");
        }
    }
}
