using System.Windows;
using FinancePlanner.ViewModels;
using FinancePlanner.Models;

namespace FinancePlanner
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }

        public MainWindow()
        {
            InitializeComponent();
            ViewModel = new MainViewModel();
            DataContext = ViewModel;
        }

        private void AddTransaction_Click(object sender, RoutedEventArgs e)
        {
            var window = new NewTransactionWindow();
            bool? result = window.ShowDialog();

            if (result == true && window.ResultTransaction != null)
            {
                ViewModel.AllTransactions.Add(window.ResultTransaction);
                ViewModel.RefreshFilteredTransactions();
            }
        }

        private void DeleteTransaction_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.SelectedTransaction != null)
            {
                ViewModel.AllTransactions.Remove(ViewModel.SelectedTransaction);
                ViewModel.RefreshFilteredTransactions();
            }
        }

        private void PrevMonth_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.SelectedMonth = ViewModel.SelectedMonth.AddMonths(-1);
        }

        private void NextMonth_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.SelectedMonth = ViewModel.SelectedMonth.AddMonths(1);
        }
    }
}
