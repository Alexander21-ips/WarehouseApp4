using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WarehouseApp4.Commands;

namespace WarehouseApp4.ViewModels
{
    public class OrganizationDialogViewModel : INotifyPropertyChanged
    {
        private string _organizationName = "";

        public string OrganizationName
        {
            get => _organizationName;
            set
            {
                _organizationName = value;
                OnPropertyChanged();
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public bool IsSaved { get; private set; } = false;

        public event EventHandler? RequestClose;

        public OrganizationDialogViewModel(string initialName = "")
        {
            OrganizationName = initialName;

            SaveCommand = new RelayCommand(_ => Save(), _ => !string.IsNullOrWhiteSpace(OrganizationName));
            CancelCommand = new RelayCommand(_ => Cancel());
        }

        private void Save()
        {
            if (!string.IsNullOrWhiteSpace(OrganizationName))
            {
                IsSaved = true;
                RequestClose?.Invoke(this, EventArgs.Empty);
            }
        }

        private void Cancel()
        {
            IsSaved = false;
            RequestClose?.Invoke(this, EventArgs.Empty);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}