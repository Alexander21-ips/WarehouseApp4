using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WarehouseApp4.ViewModels;
using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseApp4.Views
{
    public partial class WarehousesWindow : Window
    {
        private WarehousesViewModel _vm;
        private Organization _selectedOrganization;

        public WarehousesWindow(Organization organization)
        {
            InitializeComponent();
            _selectedOrganization = organization;
            _vm = new WarehousesViewModel(organization);
            DataContext = _vm;
        }

        private void ImportMenu_Click(object sender, RoutedEventArgs e)
        {
            _vm.ImportProductsCommand.Execute(null);
        }

        private void ExitMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void AddWarehouseMenu_Click(object sender, RoutedEventArgs e)
        {
            _vm.AddWarehouseCommand.Execute(null);
        }

        private void EditWarehouseMenu_Click(object sender, RoutedEventArgs e)
        {
            _vm.EditWarehouseCommand.Execute(null);
        }

        private void DeleteWarehouseMenu_Click(object sender, RoutedEventArgs e)
        {
            _vm.DeleteWarehouseCommand.Execute(null);
        }

        private void AddProductMenu_Click(object sender, RoutedEventArgs e)
        {
            _vm.AddProductCommand.Execute(null);
        }

        private void EditProductMenu_Click(object sender, RoutedEventArgs e)
        {
            _vm.EditProductCommand.Execute(null);
        }

        private void DeleteProductMenu_Click(object sender, RoutedEventArgs e)
        {
            _vm.DeleteProductCommand.Execute(null);
        }

        private void OpenInvoicesMenu_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedWarehouse == null)
            {
                MessageBox.Show("Сначала выберите склад!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var invoicesWindow = new InvoicesWindow(_vm.SelectedWarehouse.Id);
            invoicesWindow.ShowDialog();

            _vm.RefreshProducts();
        }

        private void CreateInvoiceMenu_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedWarehouse == null)
            {
                MessageBox.Show("Сначала выберите склад!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new InvoiceDialogView(_vm.SelectedWarehouse.Id);
            if (dialog.ShowDialog() == true)
            {
                var invoice = new Invoice(dialog.SelectedType, _vm.SelectedWarehouse.Id);
                invoice.Comment = dialog.Comment;

                foreach (var item in dialog.Items)
                {
                    invoice.Items.Add(item);
                }

                var invoiceService = new InvoiceService();
                invoiceService.Add(invoice);

                var result = MessageBox.Show("Создать накладную и провести?", "Вопрос",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var productService = new ProductService();
                    if (invoiceService.PostInvoice(invoice.Id, productService))
                    {
                        MessageBox.Show("Накладная проведена!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        _vm.RefreshProducts();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка проведения! Недостаточно товаров.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void EditInvoiceMenu_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedWarehouse == null)
            {
                MessageBox.Show("Сначала выберите склад!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var invoicesWindow = new InvoicesWindow(_vm.SelectedWarehouse.Id);
            invoicesWindow.ShowDialog();
        }

        private void DeleteInvoiceMenu_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedWarehouse == null)
            {
                MessageBox.Show("Сначала выберите склад!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var invoicesWindow = new InvoicesWindow(_vm.SelectedWarehouse.Id);
            invoicesWindow.ShowDialog();
        }
    }
}
