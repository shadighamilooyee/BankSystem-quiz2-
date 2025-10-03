using quiz2.LocalDb;
using quiz2.Services;
using quiz2.Tools;
using System.ComponentModel.Design;

Authentication authentication = new Authentication();
BankService bankService = new BankService();

try
{
    Login();
    Menu();
}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.ReadKey();
    Menu();
}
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
    if(LocalStorage.CurrentCardUser == null)
        Login();

    int choice = 0;

    do
    {
        Console.Clear();
        Console.WriteLine("-".PadRight(20, '-'));
        Console.WriteLine("1.Transfer");
        Console.WriteLine("2.Get My Transactions");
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
                bankService.Transfer(sourcecardnumber, destinationcardnumber, amount);               
                break;
            case 2:
                var transactionsAsSource = bankService.GetTransactionsAsSource(sourcecardnumber);
                var mytransactionsAsSource = transactionsAsSource.Select(t => new
                {
                    t.SourceCardNumber,
                    t.DestinationCardNumber,
                    t.Amount,
                    t.IsSuccessful,
                    t.TransactionDate
                });
                var transactionsAsDetination = bankService.GetTransactionsAsDetination(sourcecardnumber);
                var mytransactionsAsDetination = transactionsAsDetination.Select(t => new
                {
                    t.SourceCardNumber,
                    t.DestinationCardNumber,
                    t.Amount,
                    t.IsSuccessful,
                    t.TransactionDate
                });
                ConsolePainter.WriteTable(mytransactionsAsSource);
                ConsolePainter.WriteTable(mytransactionsAsDetination);
                Console.ReadKey();
                break;
        }
        } while (choice > 0) ;
    }