using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class InvoiceService
    {
        private DataStorage _storage = DataStorage.Instance;

        public ObservableCollection<Invoice> GetAll()
        {
            return _storage.Invoices;
        }

        public ObservableCollection<Invoice> GetByWarehouseId(int warehouseId)
        {
            return new ObservableCollection<Invoice>(
                _storage.Invoices.Where(i => i.WarehouseId == warehouseId)
            );
        }

        public Invoice? GetById(int id)
        {
            return _storage.Invoices.FirstOrDefault(i => i.Id == id);
        }

        public void Add(Invoice invoice)
        {
            _storage.Invoices.Add(invoice);
        }

        public void Update(Invoice invoice)
        {
            var existing = GetById(invoice.Id);
            if (existing != null)
            {
                existing.Number = invoice.Number;
                existing.Date = invoice.Date;
                existing.Type = invoice.Type;
                existing.Status = invoice.Status;
                existing.Comment = invoice.Comment;
                existing.Items = invoice.Items;
            }
        }

        public void Delete(int id)
        {
            var invoice = GetById(id);
            if (invoice != null)
                _storage.Invoices.Remove(invoice);
        }

        public bool PostInvoice(int invoiceId, ProductService productService)
        {
            var invoice = GetById(invoiceId);
            if (invoice == null)
            {
                return false;
            }

            if (invoice.Status == "Проведена")
            {
                return false;
            }

            if (invoice.Type == "Исходящая")
            {
                foreach (var item in invoice.Items)
                {
                    var product = productService.GetById(item.ProductArticle);
                    if (product == null || product.StockQuantity < item.Quantity)
                    {
                        return false;
                    }
                }
            }

            foreach (var item in invoice.Items)
            {
                if (invoice.Type == "Входящая")
                {
                    productService.ChangeStockQuantity(item.ProductArticle, item.Quantity);
                }
                else if (invoice.Type == "Исходящая")
                {
                    productService.ChangeStockQuantity(item.ProductArticle, -item.Quantity);
                }
            }

            invoice.Status = "Проведена";
            return true;
        }

        public bool UnpostInvoice(int invoiceId, ProductService productService)
        {
            var invoice = GetById(invoiceId);
            if (invoice == null || invoice.Status != "Проведена")
            {
                return false;
            }

            foreach (var item in invoice.Items)
            {
                if (invoice.Type == "Входящая")
                {
                    productService.ChangeStockQuantity(item.ProductArticle, -item.Quantity);
                }
                else if (invoice.Type == "Исходящая")
                {
                    productService.ChangeStockQuantity(item.ProductArticle, item.Quantity);
                }
            }

            invoice.Status = "Черновик";
            return true;
        }
    }
}