
using Microsoft.EntityFrameworkCore;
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

        private string filePath = "D:/Programming/Files/VerificationCode.txt";

        public void Transfer(string sourcecard, string destinationcard, float amount)
        {
            if (amount <= 0)
                throw new Exception("Wrong Amount");

            if (!_cardrepo.DoesCardExist(destinationcard))    
                throw new Exception("Destination Card Number Is Not Valid");

            if(!_cardrepo.IsCardActive(destinationcard))
                throw new Exception("The Destination Card Is Not Active");

            var sourcecardbalance = LocalStorage.CurrentCardUser.Balance;

            if (amount > sourcecardbalance)
                throw new Exception("You Do Not Have Enough Balance");

            float dailyLimit = 100;  

            var dailyTotal = _transactionrepo.GetSumOfDailytransfers(sourcecard);

            if (dailyTotal + amount > dailyLimit)
                throw new Exception("You Can Not Transfer More Than 100$ Daily");

            var fee = CalculateFee(amount);
            var amountwithfee = -(amount + fee);
            
            var issuccessful = true;
            try
            {            
                _cardrepo.ChangeBalance(sourcecard, amountwithfee);
                _cardrepo.ChangeBalance(destinationcard, amount);
                _cardrepo.SaveChanges();
            }
            catch(Exception) 
            {
                issuccessful = false;
            }
            finally
            {
                var transaction = new Transaction()
                {
                    SourceCardNumber = sourcecard,
                    DestinationCardNumber = destinationcard,
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    IsSuccessful = issuccessful
                };
                _transactionrepo.AddTransaction(transaction);
            }          
        }
        public string DestinationCardOwner(string destinationcard)
        {
            return _cardrepo.CardOwnerName(destinationcard);
        }
        public List<Transaction> GetTransactions(string cardnumber)
        {
            return _transactionrepo.GetMyAllTransactions(cardnumber);
        }
        public void ChangeWrongInputForCard(string cardnumber)
        {
            _cardrepo.ChangeWrongInput(cardnumber);
        }
        public bool CheckWrongInput(string cardnumber)
        {
            var card = _cardrepo.GetCardByCardNumber(cardnumber);
            if (card.WrongInput >= 3)
            {
                _cardrepo.ChangeIsActive(cardnumber, false);
                return false;
            }               
            else 
                return true;
        }
        public void ChangeCardPassword(string cardnumber, string newpassword)
        {
            _cardrepo.ChangePassword(cardnumber, newpassword);
        }
        private float CalculateFee(float amount)
        {
            var fee = 0f;

            if(amount <= 1000)
            {
                fee = amount * 0.005f;
            }
            else if(amount > 1000)
            {
                fee = amount * 0.015f;
            }
            return fee;
        }
        public void GenerateVerificationCode()
        {
            DeleteVerificationCode();

            var random = new Random();
            int code = random.Next(10000, 99999);

            string mycode = $"{code}|{DateTime.Now}";

            File.WriteAllText(filePath, mycode);
        }
        public bool CheckVerificationCode(int inputcode)
        {
            string[] parts = File.ReadAllText(filePath).Split('|');
            int code = int.Parse(parts[0]);
            DateTime createdAt = DateTime.Parse(parts[1]);

            if (DateTime.Now - createdAt > TimeSpan.FromMinutes(5))
                throw new Exception("Verification Code Expired.");
             
            return code == inputcode;
        }
        private void DeleteVerificationCode()
        {
            File.WriteAllText(filePath, string.Empty);
        }
    }
}
