
using quiz2.Entities;

namespace quiz2.Interfaces.IRepository
{
    public interface ITransactionRepository
    {
        List<Transaction> GetMyAllTransactions(string cardnumber);
        void AddTransaction(Transaction transaction);
        float GetSumOfDailytransfers(string sourcecardnumber);
    }
}
