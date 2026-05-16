using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Linq;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class OrganizationService : IDataService<Organization>
    {
        private DataStorage _storage = DataStorage.Instance;

        public ObservableCollection<Organization> GetAll()
        {
            return _storage.Organizations;
        }

        public Organization? GetById(object id)
        {
            if (int.TryParse(id.ToString(), out int intId))
                return _storage.Organizations.FirstOrDefault(o => o.Id == intId);
            return null;
        }

        public void Add(Organization item)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
                throw new ArgumentException("Название организации не может быть пустым");

            _storage.Organizations.Add(item);
        }

        public void Update(Organization item)
        {
            var existing = GetById(item.Id);
            if (existing != null)
            {
                existing.Name = item.Name;
            }
        }

        public void Delete(object id)
        {
            var org = GetById(id);
            if (org != null)
            {
                var warehousesToDelete = _storage.Warehouses.Where(w => w.OrganizationId == org.Id).ToList();
                foreach (var wh in warehousesToDelete)
                {
                    var productsToDelete = _storage.Products.Where(p => wh.Products.Contains(p)).ToList();
                    foreach (var p in productsToDelete)
                        _storage.Products.Remove(p);
                    _storage.Warehouses.Remove(wh);
                }
                _storage.Organizations.Remove(org);
            }
        }
    }
}
