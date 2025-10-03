
using quiz2.Entities;
using quiz2.Interfaces.IRepository;
using quiz2.Interfaces.IService;
using quiz2.LocalDb;
using quiz2.Repositories;

namespace quiz2.Services
{
    public class BankService : IBankService
    {
        private readonly ICardRepository _cardrepo = new CardRepository();
        private readonly ITransactionRepository _transactionrepo = new TransactionRepository();

        public void Transfer(string sourcecard, string destinationcard, float amount)
        {
            if (amount <= 0)
                throw new Exception("Wrong Amount");

            var destcard = _cardrepo.GetCardByCardNumber(destinationcard);

            if (destcard == null)
                throw new Exception("Destination Card Number Is Not Valid");

            var sourcecardbalance = LocalStorage.CurrentCardUser.Balance;

            if (amount > sourcecardbalance)
                throw new Exception("You Do Not Have Enough Balance");

            float dailyLimit = 100;

            var dailyTotal = _transactionrepo.GetSumOfDailytransfers(sourcecard);

            if (dailyTotal + amount > dailyLimit)
                throw new Exception("You Can Not Transfer More Than 100$ Daily");

            var negativeamount = amount * -1;
            _cardrepo.ChangeBalance(sourcecard, negativeamount);

            _cardrepo.ChangeBalance(destinationcard, amount);

            var transaction = new Transaction()
            {
                SourceCardNumber = sourcecard,
                DestinationCardNumber = destinationcard,
                Amount = amount,
                TransactionDate = DateTime.Now,
                IsSuccessful = true
            };
            _transactionrepo.AddTransaction(transaction);
        }
        public List<Transaction> GetTransactionsAsSource(string cardnumber)
        {
            return _transactionrepo.GetMyAllTransactionsAsSource(cardnumber);
        }
        public List<Transaction> GetTransactionsAsDetination(string cardnumber)
        {
            return _transactionrepo.GetMyAllTransactionsAsDetination(cardnumber);
        }
        public void ChangeWrongInputForCard(string cardnumber)
        {
            _cardrepo.ChangeWrongInput(cardnumber);
        }
        public bool CheckWrongInput(string cardnumber)
        {
            var card = _cardrepo.GetCardByCardNumber(cardnumber);
            if (card.WrongInput >= 3)
                return false;
            else 
                return true;
        }
    }
}
