using quiz2.Entities;

namespace quiz2.Interfaces.IRepository
{
    public interface ICardRepository
    {
        List<Card> GetAllCards();
        Card GetCardByCardNumber(string cardnumber);
        void ChangeIsActive(string cardnumber, bool isActive);
        void ChangeBalance(string cardnumber, float amount);
        Card GetCardForAuthentication(string cardnumber, string password);
        void ChangeWrongInput(string cardnumber);
    }
}
