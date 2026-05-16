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
using System.Collections.ObjectModel;
using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseApp4.Views
{
    public partial class InvoiceDialogView : Window
    {
        private int _warehouseId;
        private ObservableCollection<InvoiceItem> _items;

        public string SelectedType { get; private set; } = "";
        public string Comment { get; private set; } = "";
        public ObservableCollection<InvoiceItem> Items => _items;

        public InvoiceDialogView(int warehouseId)
        {
            InitializeComponent();
            _warehouseId = warehouseId;
            _items = new ObservableCollection<InvoiceItem>();
            ItemsListView.ItemsSource = _items;
            TypeComboBox.SelectedIndex = 0;
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new InvoiceItemDialogView(_warehouseId);
            if (dialog.ShowDialog() == true)
            {
                _items.Add(new InvoiceItem(
                    dialog.ProductArticle,
                    dialog.ProductName,
                    dialog.Quantity,
                    dialog.Price
                ));
                ItemsListView.Items.Refresh();
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (ItemsListView.SelectedItem is InvoiceItem selectedItem)
            {
                _items.Remove(selectedItem);
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в накладную!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedType = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
            Comment = CommentTextBox.Text;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
