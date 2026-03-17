using System.Windows;
using CalculationJournalApp.ViewModels;

namespace CalculationJournalApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}