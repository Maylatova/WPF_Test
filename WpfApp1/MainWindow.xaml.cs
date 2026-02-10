using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace WpfDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }

   
    public class User
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public bool IsAccepted { get; set; }
    }

 
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();

        public ObservableCollection<string> Countries { get; } =
            new ObservableCollection<string> { "Україна", "Польща", "США" };

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(); }
        }

        private bool _isAccepted;
        public bool IsAccepted
        {
            get => _isAccepted;
            set { _isAccepted = value; OnPropertyChanged(); }
        }

        public User SelectedUser { get; set; }

        public ICommand AddCommand { get; }

        public MainViewModel()
        {
            AddCommand = new RelayCommand(AddUser);
        }

        private void AddUser()
        {
            if (string.IsNullOrWhiteSpace(Name) || !IsAccepted)
            {
                MessageBox.Show("Заповніть ім'я і поставте галочку!");
                return;
            }

            Users.Add(new User
            {
                Name = Name,
                Country = Country,
                IsAccepted = IsAccepted
            });

            Name = "";
            IsAccepted = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

   
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;

        public RelayCommand(Action execute)
        {
            _execute = execute;
        }

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter) => _execute();

        public event EventHandler CanExecuteChanged;
    }
}
