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

namespace WarehouseApp4.Views
{
    public partial class WarehouseDialogView : Window
    {
        public string WarehouseName { get; private set; } = "";
        public string WarehouseAddress { get; private set; } = "";

        public WarehouseDialogView()
        {
            InitializeComponent();
        }

        public WarehouseDialogView(string name, string address) : this()
        {
            WarehouseNameTextBox.Text = name;
            WarehouseAddressTextBox.Text = address;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(WarehouseNameTextBox.Text))
            {
                MessageBox.Show("Введите название склада!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            WarehouseName = WarehouseNameTextBox.Text;
            WarehouseAddress = WarehouseAddressTextBox.Text ?? "";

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
