using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;

namespace WarehouseData.Services
{
    public interface IDataService<T>
    {
        ObservableCollection<T> GetAll();
        T? GetById(object id);
        void Add(T item);
        void Update(T item);
        void Delete(object id);
    }
}
