
using quiz2.Entities;

namespace quiz2.Interfaces.IRepository
{
    public interface ITransactionRepository
    {
        List<Transaction> GetMyAllTransactionsAsSource(string sourcecardnumber);
        List<Transaction> GetMyAllTransactionsAsDetination(string destinationcardnumber);
        void AddTransaction(Transaction transaction);
        float GetSumOfDailytransfers(string sourcecardnumber);
    }
}
