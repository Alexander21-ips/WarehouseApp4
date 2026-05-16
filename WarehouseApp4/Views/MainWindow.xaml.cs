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
using WarehouseApp4.Views;

namespace WarehouseApp4.Views
{
    public partial class MainWindow : Window
    {
        private MainWindowViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();
            _vm = new MainWindowViewModel();
            DataContext = _vm;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedOrganization == null)
            {
                MessageBox.Show("Выберите организацию!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var warehousesWindow = new WarehousesWindow(_vm.SelectedOrganization);
            warehousesWindow.ShowDialog();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void AddOrganizationMenu_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OrganizationDialogView();
            if (dialog.ShowDialog() == true)
            {
                var newOrg = new WarehouseData.Models.Organization(dialog.OrganizationName);
                _vm.Organizations.Add(newOrg);
                _vm.SelectedOrganization = newOrg;
            }
        }

        private void EditOrganizationMenu_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedOrganization == null)
            {
                MessageBox.Show("Сначала выберите организацию!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new OrganizationDialogView(_vm.SelectedOrganization.Name);
            if (dialog.ShowDialog() == true)
            {
                _vm.SelectedOrganization.Name = dialog.OrganizationName;
                var index = _vm.Organizations.IndexOf(_vm.SelectedOrganization);
                if (index >= 0)
                {
                    _vm.Organizations[index] = _vm.SelectedOrganization;
                }
            }
        }

        private void DeleteOrganizationMenu_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedOrganization == null)
            {
                MessageBox.Show("Сначала выберите организацию!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new ConfirmDeleteDialogView(_vm.SelectedOrganization.Name);
            if (dialog.ShowDialog() == true)
            {
                _vm.Organizations.Remove(_vm.SelectedOrganization);
                _vm.SelectedOrganization = null;
                MessageBox.Show("Организация удалена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}