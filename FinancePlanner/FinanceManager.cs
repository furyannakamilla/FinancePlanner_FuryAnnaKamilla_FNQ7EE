using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinancePlanner.Models;


namespace FinancePlanner
{
    public class FinanceManager
    {
        public ObservableCollection<Transaction> Transactions { get; set; } = new ObservableCollection<Transaction>();

        public void AddTransaction(Transaction t)
        {
            Transactions.Add(t);
        }

        public decimal GetTotalBalance()
        {
            return Transactions
                .Sum(t => t.IsIncome ? t.Amount : -t.Amount);
        }
    }
}
