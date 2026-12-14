// ============================================================================
// GIK299 – F5: BankAccount steg 2
// Startpunkt för programmet. Main skapar ett konto, sätter kontotyp och
// provar insättning och uttag, även ett uttag som är större än saldot.
// ============================================================================

namespace GIK299_F5_BankAccount;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account1 = new BankAccount("Ulrika", 5000m);

        // Sätt kontotyp med ett värde från enumen AccountType
        account1.Type = AccountType.Business;

        Console.WriteLine($"Kontotyp: {account1.Type}");
        Console.WriteLine($"Ränta: {account1.GetInterestRate()}");
        Console.WriteLine();

        account1.Deposit(10000m);

        Console.WriteLine($"Saldo: {account1.GetBalance()}");

        Console.WriteLine();

        account1.Withdraw(2000m);

        Console.WriteLine($"Saldo: {account1.GetBalance()}");

        // Uttaget är större än saldot, så Withdraw skriver ut ett felmeddelande
        account1.Withdraw(20000m);

        Console.WriteLine($"Saldo: {account1.GetBalance()}");
    }
}
