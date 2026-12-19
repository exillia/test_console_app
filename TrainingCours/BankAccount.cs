namespace TrainingCours;

public class BankAccount
{
    public string Owner = "";
    public string Number = "";
    public int Balance = 0;
    public int OperationsCount = 0;

    public void ShowInfo()
    {
        Console.WriteLine($"Власник рахунку: {Owner},\n Номер рахунку: {Number},\n Залишок на рахунку: {Balance},\n Кількість операцій: {OperationsCount}");
    }

    public void Deposit(int amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            OperationsCount++;
        }
        else
        {
            Console.WriteLine("Сума поповнення має бути більшою 0.");
        }
    }

    public bool Withdraw(int amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
            OperationsCount++;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool IsEmpty()
    {
        if (Balance == 0)
        {
            Console.WriteLine("Рахунок пустий");
            return true;
        }
        else
        {
            Console.WriteLine($"На вашому рахунку{Balance}");
            return false;
        }
    }

}
