using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CalculationJournalApp.Services;

namespace CalculationJournalApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _input;
        public string Input
        {
            get => _input;
            set { _input = value; OnPropertyChanged(); }
        }

        private string _result;
        public string Result
        {
            get => _result;
            set { _result = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> History { get; set; } = new ObservableCollection<string>();

        private DatabaseService db = new DatabaseService();
        public ICommand CalculateCommand { get; }

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            LoadHistory();
        }

        private void Calculate()
        {
            try
            {
                // Приклад: множимо на 2, можна змінити на +,-,*,/
                double res = Convert.ToDouble(Input) * 2;
                Result = res.ToString();

                db.SaveResult(Input, Result);
                History.Add($"{Input} = {Result}");
            }
            catch
            {
                Result = "Помилка!";
            }
        }

        private void LoadHistory()
        {
            var list = db.GetHistory();
            foreach (var item in list)
                History.Add($"{item.Expression} = {item.Result}");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
