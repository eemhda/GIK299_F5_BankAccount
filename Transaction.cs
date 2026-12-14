// ============================================================================
// GIK299 – F5: BankAccount steg 2
// Struct för en transaktion. En struct är en värdetyp och passar för små
// datapaket som bara håller några värden, här datum och belopp.
// ============================================================================

namespace GIK299_F5_BankAccount;

public struct Transaction
{
    public DateTime Date { get; set; }

    // Positivt belopp = insättning, negativt belopp = uttag
    public decimal Amount { get; set; }
}
