using TrainingCours;

BankAccount firstAccount = new BankAccount();
firstAccount.Owner = "Олена";
firstAccount.Number = "UA-001";
firstAccount.Balance = 0;
firstAccount.OperationsCount = 0;


BankAccount secondAccount = new BankAccount();
secondAccount.Owner = "Андрій";
secondAccount.Number = "UA-002";
secondAccount.Balance = 0;
secondAccount.OperationsCount = 0;

firstAccount.Deposit(1000);

firstAccount.Deposit(-50);

secondAccount.Deposit(300);

firstAccount.Withdraw(400);

secondAccount.Withdraw(500);

firstAccount.ShowInfo();

secondAccount.ShowInfo();

secondAccount.IsEmpty();

secondAccount.Withdraw(300);

secondAccount.IsEmpty();



