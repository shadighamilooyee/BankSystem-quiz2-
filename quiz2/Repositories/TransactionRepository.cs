

using Microsoft.EntityFrameworkCore;
using quiz2.Entities;
using quiz2.Infrastructure;
using quiz2.Interfaces.IRepository;

namespace quiz2.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context = new();
        public List<Transaction> GetMyAllTransactionsAsSource(string sourcecardnumber)
        {
            return _context.Transactions
                .AsNoTracking()
                .Include(t => t.SourceCard)
                .Where(t => t.SourceCardNumber == sourcecardnumber)
                .ToList();
        }
        public List<Transaction> GetMyAllTransactionsAsDetination(string destinationcardnumber)
        {
            return _context.Transactions
                .AsNoTracking()
                .Include(t => t.DestinationCard)
                .Where(t => t.DestinationCardNumber == destinationcardnumber)
                .ToList();
        }
        public float GetSumOfDailytransfers(string sourcecardnumber)
        {
            var today = DateTime.Today;
            return GetMyAllTransactionsAsSource(sourcecardnumber)
                .Where(t => t.TransactionDate.Date == today && t.IsSuccessful)
                .Sum(t => t.Amount);
        }
        public void AddTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
        }
    }
}
