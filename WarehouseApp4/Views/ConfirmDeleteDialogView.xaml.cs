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
    public partial class ConfirmDeleteDialogView : Window
    {
        private string _expectedName;

        public ConfirmDeleteDialogView(string organizationName)
        {
            InitializeComponent();
            _expectedName = organizationName;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ConfirmTextBox.Text == _expectedName)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Название организации не совпадает. Удаление отменено.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
