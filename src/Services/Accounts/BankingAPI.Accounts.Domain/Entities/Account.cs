namespace BankingAPI.Accounts.Domain.Entities;

public class Account
{
    public Guid Id { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }

    public decimal Balance { get; private set; }

    public string Currency { get; set; } = "ZAR";

    public AccountStatus Status { get; private set; }

    public DateTime CreatedAt { get; set; }


    public Account()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Status = AccountStatus.Active;
    }


    public void Deposit(decimal amount)
    {
        if(amount <= 0)
            throw new ArgumentException("Amount must be positive");

        Balance += amount;
    }


    public void Withdraw(decimal amount)
    {
        if(amount <= 0)
            throw new ArgumentException("Amount must be positive");

        if(amount > Balance)
            throw new InvalidOperationException("Insufficient funds");

        Balance -= amount;
    }
}