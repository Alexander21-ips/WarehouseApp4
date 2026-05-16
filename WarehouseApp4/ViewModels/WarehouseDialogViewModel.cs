using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WarehouseApp4.Commands;

namespace WarehouseApp4.ViewModels
{
    public class WarehouseDialogViewModel : INotifyPropertyChanged
    {
        private string _warehouseName = "";
        private string _warehouseAddress = "";

        public string WarehouseName
        {
            get => _warehouseName;
            set
            {
                _warehouseName = value;
                OnPropertyChanged();
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string WarehouseAddress
        {
            get => _warehouseAddress;
            set
            {
                _warehouseAddress = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public bool IsSaved { get; private set; } = false;

        public WarehouseDialogViewModel(string name = "", string address = "")
        {
            WarehouseName = name;
            WarehouseAddress = address;
            SaveCommand = new RelayCommand(_ => Save(), _ => !string.IsNullOrWhiteSpace(WarehouseName));
            CancelCommand = new RelayCommand(_ => Cancel());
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
