using quiz2.LocalDb;
using quiz2.Services;
using quiz2.Tools;
using System.ComponentModel.Design;

Authentication authentication = new Authentication();
BankService bankService = new BankService();

while (true)
{
    try
    {
        Login();
        Menu();
        void Login()
        {
            bool isLoggedIn = false;
            do
            {
                Console.Write("Please Enter Your CardNumber: ");
                string cardnumber = Console.ReadLine();
                Console.Write("Please Enter Your Password: ");
                string password = Console.ReadLine();
                if (!bankService.CheckWrongInput(cardnumber))
                    throw new Exception("Your Card Is Blocked");
                isLoggedIn = authentication.Login(cardnumber, password);
                if (!isLoggedIn)
                {
                    bankService.ChangeWrongInputForCard(cardnumber);
                    Console.WriteLine("Wrong CardNumber Or Password");
                }

            } while (!isLoggedIn);
        }
        void Menu()
        {
            if (LocalStorage.CurrentCardUser == null)
                Login();

            int choice = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("-".PadRight(20, '-'));
                Console.WriteLine("1.Transfer");
                Console.WriteLine("2.Get My Transactions");
                Console.WriteLine("3.Change My Password");
                Console.WriteLine("0.Exit");
                Console.WriteLine("-".PadRight(20, '-'));

                Console.Write("please choice a item : ");
                choice = int.Parse(Console.ReadLine());

                var sourcecardnumber = LocalStorage.CurrentCardUser.CardNumber;
                switch (choice)
                {
                    case 1:
                        Console.Write("Please Enter Destination CardNumber: ");
                        string destinationcardnumber = Console.ReadLine();
                        Console.Write("Please Enter Amount: ");
                        float amount = float.Parse(Console.ReadLine());
                        var cardowner = bankService.DestinationCardOwner(destinationcardnumber);
                        Console.WriteLine(cardowner);
                        bankService.GenerateVerificationCode();
                        Console.Write("Please Enter Verification Code: ");
                        int inputcode = int.Parse(Console.ReadLine());
                        bool check = bankService.CheckVerificationCode(inputcode);
                        if (check)
                        {
                            bankService.Transfer(sourcecardnumber, destinationcardnumber, amount);
                            Console.Write("Succeed");
                            Console.ReadKey();
                        }
                        else
                            throw new Exception("Input Code Is Incorrect");
                            break;
                    case 2:
                        var transactions = bankService.GetTransactions(sourcecardnumber);
                        var mytransactions = transactions.Select(t => new
                        {
                            t.SourceCardNumber,
                            t.DestinationCardNumber,
                            t.Amount,
                            t.IsSuccessful,
                            t.TransactionDate
                        });
                        ConsolePainter.WriteTable(mytransactions);
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.Write("Please Enter Your New Password: ");
                        string newpassword = Console.ReadLine();
                        bankService.ChangeCardPassword(sourcecardnumber, newpassword);
                        Console.Write("Password Changed");
                        Console.ReadKey();
                        break;
                }
            } while (choice > 0);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
        Console.ReadKey();
    }
}

