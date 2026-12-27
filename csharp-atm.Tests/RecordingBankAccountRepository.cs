using CsharpAtm.Domain;

namespace CsharpAtm.Tests;

class RecordingBankAccountRepository : BankAccountRepository
{
    private readonly BankAccountRepository innerRepository;
    private int saveCount;

    public RecordingBankAccountRepository(BankAccountRepository innerRepository)
    {
        this.innerRepository = innerRepository;
        saveCount = 0;
    }

    public BankAccount FindByNumber(AccountNumber accountNumber) => innerRepository.FindByNumber(accountNumber);

    public void Save(BankAccount account)
    {
        saveCount = saveCount + 1;
        innerRepository.Save(account);
    }

    public int SaveCount() => saveCount;
}
