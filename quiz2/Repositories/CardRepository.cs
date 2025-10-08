using Microsoft.EntityFrameworkCore;
using quiz2.Entities;
using quiz2.Infrastructure;
using quiz2.Interfaces.IRepository;
using System.Linq;

namespace quiz2.Repositories
{
    public class CardRepository : ICardRepository
    {
        private readonly AppDbContext _context = new();
        public Card GetCardByCardNumber(string cardnumber)
        {
            return _context.Cards
                .Include(c => c.SourceTransactions)
                .Include(c => c.DestinationTransactions)
                .FirstOrDefault(c => c.CardNumber == cardnumber)
                ?? throw new Exception("Card Not Found");
        }
        public bool DoesCardExist(string cardnumber)
        {
            return _context.Cards
                .Include(c => c.SourceTransactions)
                .Include(c => c.DestinationTransactions)
                .Any(c => c.CardNumber == cardnumber);
        }
        public Card GetCardForAuthentication(string cardnumber, string password)
        {
            return _context.Cards
                .AsNoTracking()
                .Include(c => c.SourceTransactions)
                .Include(c => c.DestinationTransactions)
                .FirstOrDefault(c => c.CardNumber == cardnumber && c.Password == password)
                ?? throw new Exception("Your Card number Or Password Is Incorrect");
        }
        public bool IsCardActive(string cardnumber)
        {
            return _context.Cards
                .Any(c => c.CardNumber == cardnumber && c.IsActive);
        }
        public void ChangeIsActive(string cardnumber, bool isActive)
        {
            var card = GetCardByCardNumber(cardnumber);
            card.IsActive = isActive;
            _context.SaveChanges();
        }
        public void ChangeBalance(string cardnumber, float amount)
        {
            var card = GetCardByCardNumber(cardnumber);
            card.Balance = card.Balance + amount;
        }
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
        public void ChangeWrongInput(string cardnumber)
        {
            var card = GetCardByCardNumber(cardnumber);
            card.WrongInput = card.WrongInput + 1;
            _context.SaveChanges();
        }
        public void ChangePassword(string cardnumber, string newpassword)
        {
            var card = GetCardByCardNumber(cardnumber);
            card.Password = newpassword;
            _context.SaveChanges();
        }
        public string CardOwnerName(string cardnumber)
        {
            return _context.Cards
                .AsNoTracking()
                .FirstOrDefault(c => c.CardNumber == cardnumber)?
                .HolderName
                ?? throw new Exception("Card Not Found");
        }
    }
}
