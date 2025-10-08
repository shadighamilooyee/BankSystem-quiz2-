using quiz2.Entities;

namespace quiz2.Interfaces.IRepository
{
    public interface ICardRepository
    {
        Card GetCardByCardNumber(string cardnumber);
        void ChangeIsActive(string cardnumber, bool isActive);
        void ChangeBalance(string cardnumber, float amount);
        Card GetCardForAuthentication(string cardnumber, string password);
        void ChangeWrongInput(string cardnumber);
        bool IsCardActive(string cardnumber);
        bool DoesCardExist(string cardnumber);
        void SaveChanges();
        void ChangePassword(string cardnumber, string newpassword);
        string CardOwnerName(string cardnumber);
    }
}
