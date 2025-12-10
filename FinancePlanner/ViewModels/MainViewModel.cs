using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Collections.Generic;
using FinancePlanner.Models;

namespace FinancePlanner.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private DateTime _selectedMonth;
        private Transaction _selectedTransaction;

        public ObservableCollection<Transaction> AllTransactions { get; }
            = new ObservableCollection<Transaction>();

        public ObservableCollection<Transaction> FilteredTransactions { get; }
            = new ObservableCollection<Transaction>();

        // Bevételek (felső táblázat)
        public IEnumerable<Transaction> IncomeTransactions
        {
            get { return FilteredTransactions.Where(t => t.IsIncome); }
        }

        // Kiadások (alsó táblázat)
        public IEnumerable<Transaction> ExpenseTransactions
        {
            get { return FilteredTransactions.Where(t => !t.IsIncome); }
        }

        public DateTime SelectedMonth
        {
            get { return _selectedMonth; }
            set
            {
                if (_selectedMonth != value)
                {
                    _selectedMonth = value;
                    OnPropertyChanged();
                    RefreshFilteredTransactions();
                }
            }
        }

        public decimal TotalIncome
        {
            get
            {
                return FilteredTransactions
                    .Where(t => t.IsIncome)
                    .Sum(t => t.Amount);
            }
        }

        public decimal TotalExpense
        {
            get
            {
                return FilteredTransactions
                    .Where(t => !t.IsIncome)
                    .Sum(t => t.Amount);
            }
        }

        public decimal Balance
        {
            get { return TotalIncome - TotalExpense; }
        }

        public ICommand AddTransactionCommand { get; private set; }
        public ICommand EditTransactionCommand { get; private set; }
        public ICommand DeleteTransactionCommand { get; private set; }

        public Transaction SelectedTransaction
        {
            get { return _selectedTransaction; }
            set
            {
                if (_selectedTransaction != value)
                {
                    _selectedTransaction = value;
                    OnPropertyChanged();
                }
            }
        }

        public MainViewModel()
        {
            // Aktuális hónap
            SelectedMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

           
            RefreshFilteredTransactions();

            AddTransactionCommand = new RelayCommand(o => AddTransaction());
            EditTransactionCommand = new RelayCommand(o => EditTransaction(), o => SelectedTransaction != null);
            DeleteTransactionCommand = new RelayCommand(o => DeleteTransaction(), o => SelectedTransaction != null);
        }

        public void RefreshFilteredTransactions()
        {
            FilteredTransactions.Clear();

            var monthStart = new DateTime(SelectedMonth.Year, SelectedMonth.Month, 1);
            var monthEnd = monthStart.AddMonths(1);

            var items = AllTransactions
                .Where(t => t.Date >= monthStart && t.Date < monthEnd);

            foreach (var item in items)
                FilteredTransactions.Add(item);

            // Összesítések és szűrt listák frissítése
            OnPropertyChanged(nameof(TotalIncome));
            OnPropertyChanged(nameof(TotalExpense));
            OnPropertyChanged(nameof(Balance));
            OnPropertyChanged(nameof(IncomeTransactions));
            OnPropertyChanged(nameof(ExpenseTransactions));
        }

        private void AddTransaction()
        {
         
        }

        private void EditTransaction()
        {
            
        }

        private void DeleteTransaction()
        {
            if (SelectedTransaction != null)
            {
                AllTransactions.Remove(SelectedTransaction);
                RefreshFilteredTransactions();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
