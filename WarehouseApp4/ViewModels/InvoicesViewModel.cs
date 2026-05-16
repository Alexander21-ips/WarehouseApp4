using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseApp4.ViewModels
{
    public class InvoicesViewModel : INotifyPropertyChanged
    {
        private InvoiceService _invoiceService;
        private ProductService _productService;
        private int _warehouseId;

        public ObservableCollection<Invoice> Invoices { get; set; }

        private Invoice? _selectedInvoice;
        public Invoice? SelectedInvoice
        {
            get => _selectedInvoice;
            set
            {
                _selectedInvoice = value;
                OnPropertyChanged();
            }
        }

        public InvoicesViewModel(int warehouseId)
        {
            _warehouseId = warehouseId;
            _invoiceService = new InvoiceService();
            _productService = new ProductService();

            Invoices = new ObservableCollection<Invoice>();
            LoadInvoices();
        }

        public void LoadInvoices()
        {
            Invoices.Clear();
            foreach (var invoice in _invoiceService.GetByWarehouseId(_warehouseId))
            {
                Invoices.Add(invoice);
            }
        }

        public bool PostInvoice()
        {
            if (SelectedInvoice == null) return false;
            return _invoiceService.PostInvoice(SelectedInvoice.Id, _productService);
        }

        public void DeleteInvoice()
        {
            if (SelectedInvoice == null) return;
            _invoiceService.Delete(SelectedInvoice.Id);
            LoadInvoices();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}