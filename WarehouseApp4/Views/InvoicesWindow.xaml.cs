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

namespace WarehouseApp4.Views
{
    public partial class InvoicesWindow : Window
    {
        private InvoicesViewModel _vm;
        private int _warehouseId;

        public InvoicesWindow(int warehouseId)
        {
            InitializeComponent();
            _warehouseId = warehouseId;
            _vm = new InvoicesViewModel(warehouseId);
            DataContext = _vm;
        }

        private void CreateInvoice_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new InvoiceDialogView(_warehouseId);
            if (dialog.ShowDialog() == true)
            {
                _vm.LoadInvoices();
            }
        }

        private void ViewInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedInvoice == null)
            {
                MessageBox.Show("Выберите накладную!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new InvoiceViewDialog(_vm.SelectedInvoice);
            dialog.ShowDialog();
        }

        private void PostInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedInvoice == null)
            {
                MessageBox.Show("Выберите накладную!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Провести накладную '{_vm.SelectedInvoice.Number}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_vm.PostInvoice())
                {
                    MessageBox.Show("Накладная проведена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка проведения! Недостаточно товаров.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedInvoice == null)
            {
                MessageBox.Show("Выберите накладную!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить накладную '{_vm.SelectedInvoice.Number}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _vm.DeleteInvoice();
                MessageBox.Show("Накладная удалена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
