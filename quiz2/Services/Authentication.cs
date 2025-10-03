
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
            var carduser = _cardrepo.GetCardForAuthentication(cardnumber, password);

            if (carduser != null)
            {
                LocalStorage.CurrentCardUser = carduser;
                return true;
            }
            return false;
        }
    }
}
