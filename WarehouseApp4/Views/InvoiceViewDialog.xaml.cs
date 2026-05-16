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
using WarehouseData.Models;

namespace WarehouseApp4.Views
{
    public partial class InvoiceViewDialog : Window
    {
        public InvoiceViewDialog(Invoice invoice)
        {
            InitializeComponent();

            NumberText.Text = invoice.Number;
            DateText.Text = invoice.Date.ToString("dd.MM.yyyy HH:mm");
            TypeText.Text = invoice.Type;
            ItemsListView.ItemsSource = invoice.Items;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
