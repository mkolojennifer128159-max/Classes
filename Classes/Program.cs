// Susing System;

class Account
{
    public int AccountNumber;
    public double Balance;

    public Account(int accNo, double balance)
    {
        AccountNumber = accNo;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"Deposited: {amount}, New Balance: {Balance}");
    }

    public virtual void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}, Remaining Balance: {Balance}");
        }
        else
        {
            Console.WriteLine("Insufficient balance!");
        }
    }
}

class SavingsAccount : Account
{
    public double InterestRate;

    public SavingsAccount(int accNo, double balance, double rate)
        : base(accNo, balance)
    {
        InterestRate = rate;
    }

    public override void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"[Savings] Withdrawn: {amount}, Balance: {Balance}");
        }
        else
        {
            Console.WriteLine("[Savings] Insufficient balance!");
        }
    }

    public void AddInterest()
    {
        double interest = Balance * InterestRate / 100;
        Balance += interest;
        Console.WriteLine($"Interest Added: {interest}, New Balance: {Balance}");
    }
}

class CurrentAccount : Account
{
    public double OverdraftLimit;

    public CurrentAccount(int accNo, double balance, double limit)
        : base(accNo, balance)
    {
        OverdraftLimit = limit;
    }

    public override void Withdraw(double amount)
    {
        if (amount <= (Balance + OverdraftLimit))
        {
            Balance -= amount;
            Console.WriteLine($"[Current] Withdrawn: {amount}, Balance: {Balance}");
        }
        else
        {
            Console.WriteLine("[Current] Overdraft limit exceeded!");
        }
    }
}

class Program
{
    static void Main()
    {
        SavingsAccount sa = new SavingsAccount(101, 5000, 5);
        CurrentAccount ca = new CurrentAccount(102, 3000, 2000);

        sa.Deposit(1000);
        sa.Withdraw(2000);
        sa.AddInterest();

        ca.Deposit(500);
        ca.Withdraw(4000);
    }
}