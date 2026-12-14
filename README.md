# GIK299_F5_BankAccount

Exempelkod till föreläsning F5 i kursen GIK299 Objektorienterad programmering, Högskolan Dalarna.

Exemplet bygger vidare på `BankAccount` från F4 (steg 1, repot `GIK299_F4_BankAccount`). I steg 2 får kontot en kontotyp (enum), en metod för uttag och en historik med transaktioner (struct).

## Filer

| Fil | Innehåll |
|---|---|
| `BankAccount.cs` | Klassen `BankAccount` med saldo, kontotyp, insättning, uttag, ränta och transaktionshistorik |
| `AccountType.cs` | Enumen `AccountType` med kontotyperna `Savings`, `Personal` och `Business` |
| `Transaction.cs` | Structen `Transaction` med datum och belopp |
| `Program.cs` | `Main` som skapar ett konto och provar metoderna |

## Nytt sedan steg 1

- **enum:** `AccountType` är en egen typ med ett fast antal värden. Den ligger i en egen fil och används som property: `account1.Type = AccountType.Business;`
- **switch på enum:** `GetInterestRate()` returnerar olika ränta beroende på kontotyp.
- **struct:** `Transaction` är en värdetyp som håller ett datum och ett belopp.
- **List\<Transaction\>:** varje insättning och uttag sparas i en privat lista. Uttag sparas med negativt belopp.
- **Withdraw:** stoppar belopp som är 0 eller mindre, och kastar en exception om saldot inte räcker. Exceptionen fångas direkt i metoden och ett felmeddelande skrivs ut.
- **decimal:** `m` efter talet (`5000m`, `0.02m`) betyder att det är en `decimal`.

## Köra programmet

Öppna `GIK299_F5_BankAccount.csproj` i Visual Studio eller Rider och kör, eller kör i en terminal:

```
dotnet run
```

Förväntad utskrift:

```
Kontotyp: Business
Ränta: 0.01

Saldo: 15000

Saldo: 13000
Fel: Otillräckligt saldo för uttag.
Saldo: 13000
```

Räntan kan skrivas `0,01` om datorn har svenska inställningar.

## Prova själv

1. Ändra kontotypen till `AccountType.Savings`. Vilken ränta får du nu?
2. Lägg till en fjärde kontotyp i `AccountType` och ett nytt `case` i `GetInterestRate()`.
3. Skriv en metod i `BankAccount` som skriver ut alla transaktioner i historiken med en `foreach`-loop.
