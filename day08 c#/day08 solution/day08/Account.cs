using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08
{
    public struct Account
    {
        // Private attributes (Encapsulated)
        private int _accountId;
        private string _accountHolder;
        private decimal _balance;

        // Public properties (Controlled Access)
        public int AccountId
        {
            get => _accountId;
            set => _accountId = value;
        }

        public string AccountHolder
        {
            get => _accountHolder;
            set => _accountHolder = value;
        }

        public decimal Balance
        {
            get => _balance;
            set => _balance = value >= 0 ? value : throw new ArgumentException("Balance cannot be negative.");
        }

        public Account(int id, string holder, decimal initialBalance)
        {
            _accountId = id;
            _accountHolder = holder;
            _balance = initialBalance >= 0 ? initialBalance : 0;
        }

        public void DisplayAccountInfo()
        {
            Console.WriteLine($"ID: {AccountId} | Holder: {AccountHolder} | Balance: {Balance:C}");
        }
    } 
}
