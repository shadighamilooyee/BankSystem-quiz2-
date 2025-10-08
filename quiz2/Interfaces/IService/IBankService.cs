
using quiz2.Entities;
using quiz2.Interfaces.IRepository;
using quiz2.Interfaces.IService;
using quiz2.LocalDb;
using quiz2.Repositories;

namespace quiz2.Services
{
    public interface IBankService
    {
        void Transfer(string sourcecard, string destinationcard, float amount);
        List<Transaction> GetTransactions(string cardnumber);
        void ChangeWrongInputForCard(string cardnumber);
        bool CheckWrongInput(string cardnumber);
        void ChangeCardPassword(string cardnumber, string newpassword);
        string DestinationCardOwner(string destinationcard);
        void GenerateVerificationCode();
        bool CheckVerificationCode(int inputcode);
    }
}
