using System;
using System.Windows;
using FinancePlanner.Models;

namespace FinancePlanner
{
    public partial class NewTransactionWindow : Window
    {
        // Ezen keresztül kapjuk vissza az új tranzakciót
        public Transaction ResultTransaction { get; private set; }

        // Kategória-listák
        private readonly string[] _incomeCategories = new string[]
        {
            "Egyéb",
            "Fizetés",
            "Ösztöndíj"
        };

        private readonly string[] _expenseCategories = new string[]
        {
            "Adomány",
            "Bevásárlás",
            "Egyéb",
            "Egészség",
            "Étterem",
            "Közlekedés",
            "Otthon",
            "Ruházat",
            "Számlák",
            "Szórakozás",
            "Utazás"
        };

        public NewTransactionWindow()
        {
            InitializeComponent();
            
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            
            LoadCategories(false); // induláskor Kiadás
        }

        private void LoadCategories(bool isIncome)
        {
            
            if (cmbCategory == null)
                return;

            if (isIncome)
            {
                cmbCategory.ItemsSource = _incomeCategories;
            }
            else
            {
                cmbCategory.ItemsSource = _expenseCategories;
            }

            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        
        private void TransactionType_Checked(object sender, RoutedEventArgs e)
        {
            if (rbIncome == null || cmbCategory == null)
                return;

            bool isIncome = rbIncome.IsChecked == true;
            LoadCategories(isIncome);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            decimal amount;
            decimal.TryParse(txtAmount.Text, out amount);

            bool isIncome = (rbIncome != null && rbIncome.IsChecked == true);

            var t = new Transaction
            {
                Category = cmbCategory.SelectedItem != null
                            ? cmbCategory.SelectedItem.ToString()
                            : string.Empty,
                Description = txtDescription.Text,          // opcionális
                Amount = amount,
                Date = dpDate.SelectedDate.HasValue
                            ? dpDate.SelectedDate.Value
                            : DateTime.Now,
                IsIncome = isIncome
            };

            ResultTransaction = t;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
