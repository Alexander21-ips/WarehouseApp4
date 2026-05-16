using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Numerics;
using System.Text;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class WarehouseService : IDataService<Warehouse>
    {
        private DataStorage _storage = DataStorage.Instance;

        public ObservableCollection<Warehouse> GetAll()
        {
            return _storage.Warehouses;
        }

        public ObservableCollection<Warehouse> GetByOrganizationId(int orgId)
        {
            return new ObservableCollection<Warehouse>(
                _storage.Warehouses.Where(w => w.OrganizationId == orgId)
            );
        }

        public Warehouse? GetById(object id)
        {
            if (int.TryParse(id.ToString(), out int intId))
                return _storage.Warehouses.FirstOrDefault(w => w.Id == intId);
            return null;
        }

        public void Add(Warehouse item)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
                throw new ArgumentException("Название склада не может быть пустым");

            _storage.Warehouses.Add(item);

            var org = _storage.Organizations.FirstOrDefault(o => o.Id == item.OrganizationId);
            if (org != null)
                org.Warehouses.Add(item);
        }

        public void Update(Warehouse item)
        {
            var existing = GetById(item.Id);
            if (existing != null)
            {
                existing.Name = item.Name;
                existing.Address = item.Address;
            }
        }

        public void Delete(object id)
        {
            var warehouse = GetById(id);
            if (warehouse != null)
            {
                var productsToDelete = _storage.Products.Where(p => warehouse.Products.Contains(p)).ToList();
                foreach (var p in productsToDelete)
                    _storage.Products.Remove(p);

                _storage.Warehouses.Remove(warehouse);

                var org = _storage.Organizations.FirstOrDefault(o => o.Id == warehouse.OrganizationId);
                if (org != null)
                    org.Warehouses.Remove(warehouse);
            }
        }
    }
}
