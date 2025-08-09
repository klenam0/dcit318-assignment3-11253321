using System;
using System.Collections.Generic;

namespace FinanceApp
{
    public class FinanceApp
    {
        private List<Transaction> _transactions = new();

        public void Run()
        {
            // i. Instantiate a SavingsAccount
            var account = new SavingsAccount("ACC123", 1000m);

            // ii. Create three transactions
            var t1 = new Transaction(1, DateTime.Now, 150m, "Groceries");
            var t2 = new Transaction(2, DateTime.Now, 300m, "Utilities");
            var t3 = new Transaction(3, DateTime.Now, 700m, "Entertainment");

            // iii. Create processors and process each transaction
            ITransactionProcessor mobile = new MobileMoneyProcessor();
            ITransactionProcessor bank = new BankTransferProcessor();
            ITransactionProcessor crypto = new CryptoWalletProcessor();

            Console.WriteLine("--- Processing ---");
            mobile.Process(t1);   // MobileMoneyProcessor -> Transaction 1
            bank.Process(t2);     // BankTransferProcessor -> Transaction 2
            crypto.Process(t3);   // CryptoWalletProcessor -> Transaction 3

            Console.WriteLine("\n--- Applying to account ---");
            // iv. Apply each transaction to the SavingsAccount
            account.ApplyTransaction(t1);
            account.ApplyTransaction(t2);
            account.ApplyTransaction(t3);

            // v. Add all transactions to _transactions
            _transactions.Add(t1);
            _transactions.Add(t2);
            _transactions.Add(t3);

            Console.WriteLine("\n--- Final Transaction Log ---");
            foreach (var t in _transactions)
            {
                Console.WriteLine(t); // record's ToString() prints the values
            }
        }
    }
}
