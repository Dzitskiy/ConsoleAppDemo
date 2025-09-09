using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem
{
    public class Bank
    {
        public string BankName { get; set; }
        public List<BankAccount> Accounts { get; set; }

        public Bank(string bankName)
        {
            BankName = bankName;
            Accounts = new List<BankAccount>();
        }
        public void AddAccount(BankAccount account)
        {
            Accounts.Add(account);
        }
    }
}
