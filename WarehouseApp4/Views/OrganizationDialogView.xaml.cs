using System.Windows;
using WarehouseApp4.ViewModels;

namespace WarehouseApp4.Views
{
    public partial class OrganizationDialogView : Window
    {
        public string OrganizationName { get; private set; } = "";

        public OrganizationDialogView()
        {
            InitializeComponent();
        }

        public OrganizationDialogView(string initialName) : this()
        {
            OrgNameTextBox.Text = initialName;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(OrgNameTextBox.Text))
            {
                MessageBox.Show("Введите название организации!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrganizationName = OrgNameTextBox.Text;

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
