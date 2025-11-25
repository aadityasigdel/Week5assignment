public class BankAccount
{
    private int accountNumber;
    private double balance;

    public int AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
        }
    }

    public BankAccount(int accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;
        if (initialBalance > 0)
        {
            this.balance = initialBalance;
        }
        else
        {
            this.balance = 0;
        }
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"The Deposited amount is: Rs {amount}.\n The new balance: Rs {balance}");
        }
        else
        {
            Console.WriteLine("You must desposit more than Rs 0.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Your must withdraw more than Rs 0.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Your account donot have enough balance");
        }
        else
        {
            balance -= amount;
            Console.WriteLine($"The Withdrawl amount: Rs {amount}.\nThe new balance: Rs {balance}");
        }
    }
}