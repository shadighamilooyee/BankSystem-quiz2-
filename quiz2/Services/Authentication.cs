
using quiz2.Interfaces.IRepository;
using quiz2.Interfaces.IService;
using quiz2.LocalDb;
using quiz2.Repositories;

namespace quiz2.Services
{
    public class Authentication : IAuthentication
    {
        private readonly ICardRepository _cardrepo = new CardRepository();
        public bool Login(string cardnumber, string password)
        {
            if (cardnumber.Length != 16)
                throw new Exception("Card Number Must Have 16 Characters");

            var carduser = _cardrepo.GetCardForAuthentication(cardnumber, password);

            LocalStorage.CurrentCardUser = carduser;
            return true;
        }
    }
}
