using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace lab7
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly LuggageCatalog catalog = new LuggageCatalog();

        public ObservableCollection<Passenger> Passengers => catalog.Passengers;
        public ObservableCollection<Passenger> Top3Result { get; set; } = new ObservableCollection<Passenger>();
        public ObservableCollection<string> GroupResult { get; set; } = new ObservableCollection<string>();

        public string NewName { get; set; } = "Іванов Іван Іванович";
        public string NewCount { get; set; } = "5";
        public string NewWeight { get; set; } = "25.5";
        public string SearchText { get; set; } = "";

        public ICommand AddCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand Top3Command { get; }
        public ICommand AverageCommand { get; }
        public ICommand GroupCommand { get; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            AddCommand = new RelayCommand(AddPassenger);
            SaveCommand = new RelayCommand(() => catalog.Save());
            LoadCommand = new RelayCommand(LoadData);
            SearchCommand = new RelayCommand(DoSearch);
            Top3Command = new RelayCommand(ShowTop3);
            AverageCommand = new RelayCommand(ShowAverage);
            GroupCommand = new RelayCommand(ShowGroups);

            // Демо-дані
            catalog.Passengers.Add(new Passenger("Петров Петро Петрович", 8, 35.5));
            catalog.Passengers.Add(new Passenger("Ковальчук Анна Олегівна", 3, 18.0));
            catalog.Passengers.Add(new Passenger("Шевченко Тарас Григорович", 12, 45.0));
            catalog.Passengers.Add(new Passenger("Сидоренко Ігор Миколайович", 6, 28.0));
            catalog.Passengers.Add(new Passenger("Лисенко Олена Василівна", 15, 52.0));
        }

        private void AddPassenger()
        {
            try
            {
                int count = int.Parse(NewCount);
                double weight = double.Parse(NewWeight.Replace(".", ","));
                catalog.Passengers.Add(new Passenger(NewName, count, weight));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void LoadData()
        {
            catalog.Load();
            OnPropertyChanged(nameof(Passengers));
        }

        private void DoSearch()
        {
            var result = catalog.SearchByNamePart(SearchText);
            MessageBox.Show($"Знайдено: {result.Count} пасажирів", "Пошук");
        }

        private void ShowTop3()
        {
            Top3Result.Clear();
            foreach (var p in catalog.GetTop3ByItemsCount())
                Top3Result.Add(p);
            OnPropertyChanged(nameof(Top3Result));
        }

        private void ShowAverage()
        {
            double avg = catalog.GetAverageWeight();
            MessageBox.Show($"Середня вага багажу: {avg:F2} кг", "Статистика");
        }

        private void ShowGroups()
        {
            GroupResult.Clear();
            foreach (var line in catalog.GroupByItemsCount())
                GroupResult.Add(line);
            OnPropertyChanged(nameof(GroupResult));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action execute;
        public RelayCommand(Action execute) => this.execute = execute;
        public event EventHandler CanExecuteChanged;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => execute();
    }
}