
using BankingSystem;

var bank = new Bank("MyBank");

Console.WriteLine($"Bank: {bank.BankName}");

var user = new User("John Doe");


var account = new BankAccount ("1", user);

bank.AddAccount(account);

Console.WriteLine($"Balance: {account.Balance}");

account.Deposit(100);

Console.WriteLine($"Balance after deposit: {account.Balance}");


