namespace CsharpAtm.Domain;

interface BankAccountRepository
{
    BankAccount FindByNumber(AccountNumber accountNumber);
    void Save(BankAccount account);
}
