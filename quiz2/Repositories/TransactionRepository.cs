

using Microsoft.EntityFrameworkCore;
using quiz2.Entities;
using quiz2.Infrastructure;
using quiz2.Interfaces.IRepository;

namespace quiz2.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context = new();
        public List<Transaction> GetMyAllTransactions(string cardnumber)
        {
            return _context.Transactions
                .AsNoTracking()
                .Include(t => t.DestinationCard)
                .Where(t => t.DestinationCardNumber == cardnumber || t.SourceCardNumber == cardnumber)
                .ToList();
        }
        public float GetSumOfDailytransfers(string cardnumber)
        {
            var today = DateTime.Today;
            return GetMyAllTransactions(cardnumber)
                .Where(t => t.SourceCardNumber == cardnumber && 
                t.TransactionDate.Date == today 
                && t.IsSuccessful)
                .Sum(t => t.Amount);
        }
        public void AddTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
        }
    }
}
