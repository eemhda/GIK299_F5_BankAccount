// ============================================================================
// GIK299 – F5: BankAccount steg 2
// Klassen BankAccount från F4, utökad med kontotyp (enum), uttag och en
// historik med transaktioner (struct).
// ============================================================================

namespace GIK299_F5_BankAccount;

public class BankAccount
{
    // Privat fält: saldot kan bara ändras via klassens egna metoder
    private decimal balance;

    // Privat lista med alla transaktioner på kontot
    private List<Transaction> transactionHistory;

    public string Owner { get; set; }

    // Property av vår egen enum-typ
    public AccountType Type { get; set; }

    public BankAccount(string owner, decimal startBalance)
    {
        Owner = owner;
        balance = startBalance;
        transactionHistory = new List<Transaction>();
    }

    // Sätter in pengar på kontot. Beloppet måste vara större än 0.
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Beloppet måste vara större än 0");
            return;
        }

        balance += amount;

        // Spara insättningen i historiken
        transactionHistory.Add(new Transaction
        {
            Date = DateTime.Now,
            Amount = amount
        });
    }

    // Tar ut pengar från kontot. Det går inte att ta ut mer än saldot.
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Beloppet måste vara större än 0");
            return;
        }

        try
        {
            if (amount > balance)
            {
                throw new InvalidOperationException("Otillräckligt saldo för uttag.");
            }

            balance -= amount;

            // Uttag sparas med negativt belopp
            transactionHistory.Add(new Transaction
            {
                Date = DateTime.Now,
                Amount = -amount
            });
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Fel: {ex.Message}");
        }
    }

    // Returnerar saldot, eftersom fältet balance är privat
    public decimal GetBalance()
    {
        return balance;
    }

    // Returnerar räntesatsen beroende på kontotyp (0.02m = 2 %)
    public decimal GetInterestRate()
    {
        switch (Type)
        {
            case AccountType.Savings:
                return 0.02m;
            case AccountType.Personal:
                return 0.0m;
            case AccountType.Business:
                return 0.01m;
            default:
                return 0.0m;
        }
    }
}
