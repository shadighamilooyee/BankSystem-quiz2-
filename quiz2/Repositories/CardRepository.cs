using Microsoft.EntityFrameworkCore;
using quiz2.Entities;
using quiz2.Infrastructure;
using quiz2.Interfaces.IRepository;

namespace quiz2.Repositories
{
    public class CardRepository : ICardRepository
    {
        private readonly AppDbContext _context = new();
        public List<Card> GetAllCards()
        {
            return _context.Cards
                .AsNoTracking()
                .Include(c => c.SourceTransactions)
                .Include(c => c.DestinationTransactions)
                .ToList();
        }
        public Card GetCardByCardNumber(string cardnumber)
        {
            return _context.Cards
                .Include(c => c.SourceTransactions)
                .Include(c => c.DestinationTransactions)
                .FirstOrDefault(c => c.CardNumber == cardnumber);
        }
        public Card GetCardForAuthentication(string cardnumber, string password)
        {
            return _context.Cards
                .AsNoTracking()
                .Include(c => c.SourceTransactions)
                .Include(c => c.DestinationTransactions)
                .FirstOrDefault(c => c.CardNumber == cardnumber && c.Password == password);
        }
        public void ChangeIsActive(string cardnumber, bool isActive)
        {
            var card = GetCardByCardNumber(cardnumber);
            if (card != null)
            {
                card.IsActive = isActive;
                _context.SaveChanges();
            }
        }
        public void ChangeBalance(string cardnumber, float amount)
        {
            var card = GetCardByCardNumber(cardnumber);
            if (card != null)
            {
                card.Balance = card.Balance + amount;
                _context.SaveChanges();
            }
        }
        public void ChangeWrongInput(string cardnumber)
        {
            var card = GetCardByCardNumber(cardnumber);
            if (card != null)
            {
                card.WrongInput = card.WrongInput + 1;
                _context.SaveChanges();
            }
        }
    }
}
